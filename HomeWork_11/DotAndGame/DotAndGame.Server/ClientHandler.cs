using System.Net.Sockets;
using System.Text;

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

    public string Name { get; private set; } = "Unknown";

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

            // 第一行 = имя пользователя
            string? name = await reader.ReadLineAsync();
            Name = string.IsNullOrWhiteSpace(name) ? "Unknown" : name.Trim();

            await _server.BroadcastAsync($"* {Name} вошёл в чат");
            Console.WriteLine($"[+] {Name}");

            // 之后每一行 = сообщение
            while (true)
            {
                string? line = await reader.ReadLineAsync();
                if (line is null) break;              // 客户端断开

                Console.WriteLine($"{Name}: {line}");
                await _server.BroadcastAsync($"{Name}: {line}");
            }
        }
        catch (Exception ex) when (ex is IOException or SocketException or ObjectDisposedException)
        {
            // 连接被强制中断 — 正常情况，下面 finally 会做清理
        }
        finally
        {
            _server.Remove(this);
            await _server.BroadcastAsync($"* {Name} покинул чат");
            Console.WriteLine($"[-] {Name}");
            _client.Dispose();
        }
    }

    public async Task SendAsync(string text)
    {
        if (_writer is null) return;
        await _writer.WriteLineAsync(text);
    }
}