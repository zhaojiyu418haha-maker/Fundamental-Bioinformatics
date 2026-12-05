using System.Net;

namespace MiniHttpServer.Framework.Handlers;

public sealed class LoggingHandler : RequestHandler
{
    public override async Task HandleAsync(HttpListenerContext context)
    {
        // 只读请求信息，不碰 Response
        Console.WriteLine($"{context.Request.HttpMethod}  {context.Request.Url!.AbsolutePath}");

        // 无条件转发（包括后面会 404 的请求）
        if (Next is not null)
        {
            await Next.HandleAsync(context);
        }
    }
}