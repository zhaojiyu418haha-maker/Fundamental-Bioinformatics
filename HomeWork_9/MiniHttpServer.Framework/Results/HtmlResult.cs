using System.Net;
using System.Text;

namespace MiniHttpServer.Framework.Results;

public sealed class HtmlResult : IHttpResult
{
    private readonly string _html;
    private readonly int _statusCode;

    public HtmlResult(string html, int statusCode = 200)
    {
        _html = html;
        _statusCode = statusCode;
    }

    public string ContentType => "text/html; charset=utf-8";

    public int StatusCode => _statusCode;

    /// <summary>
    /// Формирует тело ответа без записи в поток — пригодно для модульного тестирования.
    /// </summary>
    public byte[] BuildBody() => Encoding.UTF8.GetBytes(_html);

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