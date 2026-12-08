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
        //1. 字符串转字节
        byte[] buffer = BuildBody();
        //2. 设置状态码
        response.StatusCode = _statusCode;
        //3. 设置 Content-Type
        response.ContentType = ContentType;
        //4. 设置长度
        response.ContentLength64 = buffer.Length;
        //5. 写入响应
        //使用流传输
        await response.OutputStream.WriteAsync(buffer, cancellationToken);
        //此时 HtmlResult.ExecuteAsync 完成
        //回到ControllersHandler 127行
    }
}