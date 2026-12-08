using System.Net;

namespace MiniHttpServer.Framework.Results;

public interface IHttpResult
{
    //一个可以写入 HTTP 响应的结果对象
    Task ExecuteAsync(
        HttpListenerResponse response,
        CancellationToken cancellationToken = default);
}