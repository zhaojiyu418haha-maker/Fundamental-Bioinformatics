using System.Net;
using System.Text;

namespace MiniHttpServer.Framework.Handlers;

public sealed class NotFoundHandler : RequestHandler
{
    private static readonly byte[] Body = Encoding.UTF8.GetBytes("""
        <!DOCTYPE html>
        <html lang="ru">
        <head>
          <meta charset="utf-8">
          <title>404 Not Found</title>
        </head>
        <body style="font-family: system-ui, sans-serif; text-align: center; margin-top: 15%">
          <h1>404 Not Found</h1>
          <p>Запрошенный ресурс не найден.</p>
        </body>
        </html>
        """);
    public override async Task HandleAsync(HttpListenerContext context)
    {
        HttpListenerResponse response = context.Response;
        response.StatusCode = 404;
        response.ContentType = "text/html; charset=utf-8";
        response.ContentLength64 = Body.Length;
        response.Headers["Server"] = "MiniHttpServer/1.0";

        await response.OutputStream.WriteAsync(Body);
        response.Close();

    }
}