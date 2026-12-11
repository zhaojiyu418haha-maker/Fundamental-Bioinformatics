using System.Net;
using System.Net.Sockets;

namespace DotAndGame.Server;

/// <summary>Сервер чата: принимает подключения и рассылает сообщения.</summary>
internal sealed class ChatServer
{
    private readonly TcpListener _listener;
    private readonly List<ClientHandler> _clients = new();
    private readonly object _sync = new();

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
        lock (_sync) snapshot = _clients.ToArray();   // 复制一份，避免遍历时被修改

        foreach (ClientHandler client in snapshot)
        {
            try { await client.SendAsync(text); }
            catch { Remove(client); }                 // 发送失败 = 已掉线
        }
    }

    public void Remove(ClientHandler client)
    {
        lock (_sync) _clients.Remove(client);
    }
}