using System.Net.Sockets;
using System.Text.Json;          // JSON 序列化
using DotAndGame.Shared;         // 用 Player / GameMessage

namespace DotAndGame.Services;

/// <summary>
/// Предоставляет методы подключения к TCP-серверу,
/// отправки и получения текстовых сообщений.
/// </summary>
public sealed class TcpChatClient : IDisposable
{
    private TcpClient? _client;
    private StreamReader? _reader;
    private StreamWriter? _writer;

    /// <summary>
    /// Возникает при получении сообщения от сервера.
    /// </summary>
    /// <summary>收到服务器下发的玩家列表。</summary>
    public event Action<List<Player>>? PlayersReceived;
    /// <summary>收到服务器广播的新点。</summary>
    public event Action<GamePoint>? PointAdded;
    /// <summary>收到服务器的完整状态快照。</summary>
    public event Action<List<Player>, List<GamePoint>>? GameStateReceived;
    /// <summary>
    /// Возникает при потере соединения с сервером.
    /// </summary>
    public event Action? Disconnected;

    /// <summary>收到服务器的错误/拒绝消息。</summary>
    public event Action<string>? ErrorReceived;
    /// <summary>
    /// Подключается к серверу и передаёт имя пользователя.
    /// </summary>
    /// <param name="host">Адрес сервера.</param>
    /// <param name="port">TCP-порт сервера.</param>
    /// <param name="userName">Имя пользователя.</param>
    public async Task ConnectAsync(
        string host,
        int port,
        string userName)
    {
        if (_client is not null)
        {
            throw new InvalidOperationException(
                "Клиент уже подключён.");
        }

        var client = new TcpClient();

        try
        {
            await client.ConnectAsync(host, port);

            NetworkStream stream = client.GetStream();

            var reader = new StreamReader(stream);
            var writer = new StreamWriter(stream)
            {
                AutoFlush = true  
            };

            _client = client;
            _reader = reader;
            _writer = writer;

            // Первое сообщение — имя пользователя.
            // Первое сообщение — JSON с именем пользователя.
            var join = new GameMessage
            {
                Type = "Join",
                Name = userName
            };

            await writer.WriteLineAsync(
                JsonSerializer.Serialize(join));

            // Ожидаем сообщения независимо от UI.
            _ = ReceiveMessagesAsync();
        }
        catch
        {
            client.Dispose();
            throw;
        }
    }

    /// <summary>
    /// Отправляет текстовое сообщение серверу.
    /// </summary>
    /// <summary>
    /// 发送点击坐标给服务器。
    /// </summary>
    public async Task SendPointAsync(float x, float y)
    {
        var message = new GameMessage
        {
            Type = "PlacePoint",
            X = x,
            Y = y
        };

        string json = JsonSerializer.Serialize(message);

        await _writer!.WriteLineAsync(json);
    }

    /// <summary>
    /// Непрерывно получает сообщения от сервера.
    /// </summary>
    private async Task ReceiveMessagesAsync()
    {
        try
        {
            while (_reader is not null)
            {
                string? line = await _reader.ReadLineAsync();

                if (line is null)
                {
                    Disconnected?.Invoke();
                    break;
                }

                // 把一行 JSON 还原成 GameMessage
                GameMessage? message =
                    JsonSerializer.Deserialize<GameMessage>(line);

                if (message is null)
                {
                    continue;               // 解析失败，跳过这行
                }

                if (message.Type == "Players")
                {
                    PlayersReceived?.Invoke(message.Players ?? []);
                }
                else if (message.Type == "PointAdded")
                {
                    PointAdded?.Invoke(new GamePoint
                    {
                        X = message.X,
                        Y = message.Y,
                        PlayerId = message.PlayerId ?? string.Empty,
                        Color = message.Color ?? string.Empty
                    });
                }

                // 后续的 PointAdded、GameState 类型，
                // 在后面的步骤里继续在这里加 else if 分支。
                else if (message.Type == "GameState")
                {
                    GameStateReceived?.Invoke(
                        message.Players ?? [],
                        message.Points ?? []);
                }
                else if (message.Type == "Error")
                {
                    ErrorReceived?.Invoke(
                        message.Message ?? "Ошибка");
                }
            }
        }
        catch (IOException)
        {
            
            Disconnected?.Invoke();           // ← 异常断开
        }
        catch (ObjectDisposedException)
        {
            // Соединение закрыто пользователем.
        }
    }

    /// <summary>
    /// Закрывает TCP-соединение.
    /// </summary>
    public void Dispose()
    {
        _reader?.Dispose();
        _writer?.Dispose();
        _client?.Dispose();

        _reader = null;
        _writer = null;
        _client = null;
    }
}