
using System.Net;
using System.Text;
using MiniHttpServer.Framework.Content;
namespace MiniHttpServer.Framework.Handlers;

public sealed class StaticFilesHandler : RequestHandler
{
    private const string ServerHeader = "MiniHttpServer/1.0";

    private readonly string _root;
    private readonly string _rootWithSeparator;

    public StaticFilesHandler(string root)
    {
        _root = Path.GetFullPath(root);
        _rootWithSeparator = _root.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                             + Path.DirectorySeparatorChar;
    }

    
    public override async Task HandleAsync(HttpListenerContext context)
    {
        // ① URL → 磁盘路径
        string relative = context.Request.Url!.AbsolutePath.TrimStart('/');
        if (relative.Length == 0 || relative.EndsWith('/'))
        {
            relative += "index.html";
        }

        string path = Path.GetFullPath(Path.Combine(_root, relative));

        // ② 越界 → 403，自己处理完就 return
        if (!path.StartsWith(_rootWithSeparator, StringComparison.OrdinalIgnoreCase))
        {
            byte[] forbidden = Encoding.UTF8.GetBytes("403 Forbidden");
            context.Response.StatusCode = 403;
            context.Response.ContentType = "text/plain; charset=utf-8";
            context.Response.ContentLength64 = forbidden.Length;
            await context.Response.OutputStream.WriteAsync(forbidden);
            context.Response.Close();
            return;
        }

        // ③ 不带斜杠的目录也补 index.html（/steam 也能进）
        if (Directory.Exists(path))
        {
            path = Path.Combine(path, "index.html");
        }

        // ④ 文件不存在 → 交给下一个，这里不写 404
        if (!File.Exists(path))
        {
            if (Next is not null)
            {
                await Next.HandleAsync(context);
            }
            return;
        }

        // ⑤ 发送文件
        var info = new FileInfo(path);
        HttpListenerResponse response = context.Response;

        response.StatusCode = 200;
        response.ContentType = MimeTypeProvider.Get(path);
        response.ContentLength64 = info.Length;
        response.Headers["Server"] = ServerHeader;

        await using FileStream stream = new(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        await stream.CopyToAsync(response.OutputStream);
        response.Close();
    }
}