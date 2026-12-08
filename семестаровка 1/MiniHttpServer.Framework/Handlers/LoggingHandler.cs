using System.Diagnostics;
using System.Net;
using System.Runtime.Intrinsics.Arm;

namespace MiniHttpServer.Framework.Handlers;

public sealed class LoggingHandler : RequestHandler
{
    public override async Task HandleAsync(HttpListenerContext context)
    {
        // ① 请求进来时，先记下方法、路径、开始时间
        string method = context.Request.HttpMethod;
        string path = context.Request.Url!.AbsolutePath;
        var stopwatch = Stopwatch.StartNew();

        // ② 把请求交给下一环（静态文件 → 控制器 → 404）
        if (Next is not null)
        {
            await Next.HandleAsync(context);
        }
        
        // ③ 链条跑完了，这时状态码才是最终的
        stopwatch.Stop();

        int status;
        try
        {
            status = context.Response.StatusCode;   // 响应已关闭，个别情况下读取会抛异常
        }
        catch
        {
            status = 0;
        }

        Console.WriteLine($"{method,-4} {path,-32} -> {status}  ({stopwatch.ElapsedMilliseconds} ms)");
    }
}