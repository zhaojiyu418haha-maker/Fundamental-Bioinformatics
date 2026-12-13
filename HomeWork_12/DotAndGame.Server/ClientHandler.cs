using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using DotAndGame.Shared;

namespace DotAndGame.Server;

/// <summary>Обслуживает одно подключение.</summary>
internal sealed class ClientHandler
{
    private readonly TcpClient _client;
    private readonly ChatServer _server;
    private StreamWriter? _writer;

    public ClientHandler(TcpClient client, ChatServer server)
    {
        _client = client;
        _server = server;
    }

    public Player? Player { get; private set; }

    public async Task RunAsync()
    {
        try
        {
            NetworkStream stream = _client.GetStream();

            using var reader = new StreamReader(stream, Encoding.UTF8);
            using var writer = new StreamWriter(stream, Encoding.UTF8)
            {
                AutoFlush = true          // ← 少了它消息会卡在缓冲区
            };
            _writer = writer;

            // 第一行 = JSON Join
            string? firstLine = await reader.ReadLineAsync();
            var join = JsonSerializer.Deserialize<GameMessage>(firstLine ?? "");

            string name = string.IsNullOrWhiteSpace(join?.Name)
                ? "Unknown" : join!.Name.Trim();

            // 注册玩家（服务器分配 Id 和颜色）
            Player = _server.RegisterPlayer(this, name);

            if (Player is null)
            {
                // 没有空闲颜色，拒绝连接并说明原因
                var error = new GameMessage
                {
                    Type = "Error",
                    Message = "Все цвета заняты. Попробуйте позже."
                };

                await writer.WriteLineAsync(JsonSerializer.Serialize(error));
                return;   // 走 finally 清理
            }

            Console.WriteLine($"[+] {name}");

            // 把最新玩家列表广播给所有人
            await _server.BroadcastPlayersAsync();
            // 把当前完整状态（玩家 + 点）只发给这个新客户端
            await _server.SendGameStateAsync(this);

            // 之后每一行 = сообщение
            // 之后每一行 = JSON 消息
            while (true)
            {
                string? line = await reader.ReadLineAsync();
                if (line is null) break;              // 客户端断开

                GameMessage? message =
                    JsonSerializer.Deserialize<GameMessage>(line);

                if (message is null)
                {
                    continue;
                }

                if (message.Type == "PlacePoint")
                {
                    // 校验坐标合法性
                    if (!float.IsFinite(message.X) ||
                        !float.IsFinite(message.Y) ||
                        message.X < 0 || message.X > 1 ||
                        message.Y < 0 || message.Y > 1)  
                    {
                        continue;
                    }

                    await _server.HandlePlacePointAsync(
                        this, message.X, message.Y);
                }
            }
        }
        catch (Exception ex) when (ex is IOException or SocketException or ObjectDisposedException)
        {
            // 连接被强制中断 — 正常情况，下面 finally 会做清理
        }
        finally
        {
            _server.Remove(this);
            await _server.BroadcastPlayersAsync();   // 掉线后同步列表
            Console.WriteLine($"[-] {Player?.Name}");
            _client.Dispose();
        }
    }

    public async Task SendAsync(string text)
    {
        if (_writer is null) return;
        await _writer.WriteLineAsync(text);
    }
}