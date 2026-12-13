using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using DotAndGame.Shared;

namespace DotAndGame.Server;

/// <summary>Сервер: принимает подключения и рассылает сообщения.</summary>
internal sealed class ChatServer
{
    private readonly TcpListener _listener;
    private readonly List<ClientHandler> _clients = new();
    private readonly Dictionary<ClientHandler, Player> _byConnection = new();
    private readonly object _sync = new();

    private readonly GameState _state = new();

    public ChatServer(IPAddress address, int port)
        => _listener = new TcpListener(address, port);

    public async Task RunAsync()
    {
        _listener.Start();
        Console.WriteLine($"Сервер запущен: {_listener.LocalEndpoint}");

        while (true)
        {
            TcpClient tcpClient = await _listener.AcceptTcpClientAsync();
            var handler = new ClientHandler(tcpClient, this);

            lock (_sync) _clients.Add(handler);
            _ = handler.RunAsync();       // 不 await：每个客户端各自跑
        }
    }

    /// <summary>Рассылает текст всем подключённым клиентам.</summary>
    public async Task BroadcastAsync(string text)
    {
        ClientHandler[] snapshot;
        lock (_sync) snapshot = _clients.ToArray();

        foreach (ClientHandler client in snapshot)
        {
            try { await client.SendAsync(text); }
            catch { Remove(client); }
        }
    }

    public void Remove(ClientHandler client)
    {
        Player? player;
        lock (_sync)
        {
            _clients.Remove(client);
            player = _byConnection.TryGetValue(client, out Player? p) ? p : null;
            if (player is not null)
            {
                _byConnection.Remove(client);
            }
        }

        if (player is not null)
        {
            _state.RemovePlayer(player.Id);
        }
    }

    public Player? RegisterPlayer(ClientHandler handler, string name)
    {
        Player? player = _state.AddPlayer(name);

        if (player is null)
        {
            return null;   // 调色板耗尽，注册失败
        }

        lock (_sync) _byConnection[handler] = player;

        return player;
    }

    public async Task BroadcastPlayersAsync()
    {
        List<Player> players = _state.GetPlayersSnapshot();

        var message = new GameMessage
        {
            Type = "Players",
            Players = players
        };

        await BroadcastAsync(JsonSerializer.Serialize(message));
    }

    public async Task HandlePlacePointAsync(
        ClientHandler handler,
        float x,
        float y)
    {
        Player? player;
        lock (_sync)
        {
            player = _byConnection.TryGetValue(handler, out Player? p) ? p : null;
        }

        if (player is null)
        {
            return;
        }

        GamePoint point = _state.AddPoint(player.Id, x, y);

        var message = new GameMessage
        {
            Type = "PointAdded",
            PlayerId = point.PlayerId,
            X = point.X,
            Y = point.Y,
            Color = point.Color
        };

        await BroadcastAsync(JsonSerializer.Serialize(message));
    }

    public async Task SendGameStateAsync(ClientHandler handler)
    {
        List<Player> players = _state.GetPlayersSnapshot();
        List<GamePoint> points = _state.GetPointsSnapshot();

        var message = new GameMessage
        {
            Type = "GameState",
            Players = players,
            Points = points
        };

        await handler.SendAsync(JsonSerializer.Serialize(message));
    }
}