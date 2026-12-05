using System.Net;
using System.Text.Json;

namespace MiniHttpServer.Framework.Results;

public sealed class JsonResult : IHttpResult
{
    private readonly object _data;
    private readonly int _statusCode;

    public JsonResult(object data, int statusCode = 200)
    {
        _data = data;
        _statusCode = statusCode;
    }

    public string ContentType => "application/json; charset=utf-8";

    public int StatusCode => _statusCode;

    /// <summary>
    /// Формирует тело ответа без записи в поток — пригодно для модульного тестирования.
    /// </summary>
    public byte[] BuildBody() => JsonSerializer.SerializeToUtf8Bytes(_data);

    public async Task ExecuteAsync(
        HttpListenerResponse response,
        CancellationToken cancellationToken = default)
    {
        byte[] buffer = BuildBody();

        response.StatusCode = _statusCode;
        response.ContentType = ContentType;
        response.ContentLength64 = buffer.Length;

        await response.OutputStream.WriteAsync(buffer, cancellationToken);
    }
}