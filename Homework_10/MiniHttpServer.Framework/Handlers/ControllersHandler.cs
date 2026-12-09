using System.Text;                             // Encoding
using System.Net;
using System.Reflection;                       // Assembly / Type
using MiniHttpServer.Framework.Attributes;     // [Controller]
using MiniHttpServer.Framework.Controllers;         // BaseController
using MiniHttpServer.Framework.Results;          // IHttpResult
using MiniHttpServer.Framework.Routing;             // RequestInputParser
using MiniHttpServer.Framework.Authentication;

namespace MiniHttpServer.Framework.Handlers;




public sealed class ControllersHandler : RequestHandler
{
    private readonly IUserSessionService _sessionService;

    public ControllersHandler(IUserSessionService sessionService)
    {
        _sessionService = sessionService;
    }

    public override async Task HandleAsync(HttpListenerContext context)
    {
        string path = context.Request.Url!.AbsolutePath;
        string[] seg = path.Split('/', StringSplitOptions.RemoveEmptyEntries);

        if (seg.Length == 2)
        {
            Assembly controllersAssembly = Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly();

            foreach (Type type in ControllerRouteResolver.FindControllers(
                         controllersAssembly.GetTypes(), seg[0]))
            {
                // 找到控制器后，在它里面找方法
                foreach (MethodInfo method in ControllerRouteResolver.FindActions(
                             type, seg[1], context.Request.HttpMethod))
                {
                    // ★ 鉴权：在参数绑定之前
                    string? sessionId = context.Request.Cookies["sessionId"]?.Value;

                    if (!AuthorizePolicy.Allows(type, method, _sessionService, sessionId))
                    {
                        await WriteAsync(context, 401, "401 Unauthorized");
                        return;                 // ← 必须 return，不能落到 Next
                    }

                    var inputs = await ReadInputsAsync(context);
                    // ① 先组装参数；缺参数或类型不对 → 400，直接返回
                    if (!ParameterBinder.TryBind(inputs, method.GetParameters(), out object?[] args, out string error))
                    {
                        await WriteAsync(context, 400, $"400 Bad Request: {error}");
                        return;
                    }

                        // ② 参数齐了，创建实例并调用（把上下文注入控制器）
                        object? instance;
                        try
                        {
                            instance = Activator.CreateInstance(type);
                        }
                        catch (Exception ex) when (ex is MissingMethodException or TargetInvocationException)
                        {
                            await WriteAsync(context, 500,
                                "控制器必须具有公共无参构造函数。");
                            return;
                        }

                        if (instance is not BaseController controller)
                        {
                            await WriteAsync(context, 500,
                                "控制器必须继承自 BaseController。");
                            return;
                        }

                        controller.Initialize(context, _sessionService);

                        // ③ 通过反射调用方法，拆开 TargetInvocationException
                        object? actionResult;
                    try
                    {
                        actionResult = method.Invoke(instance, args);
                        // 动作返回 Task<IHttpResult> 时，等它完成再取结果
                        if (actionResult is Task<IHttpResult> pending)
                        {
                            actionResult = await pending;
                        }
                    }
                    catch (TargetInvocationException ex) when (ex.InnerException is not null)
                    {
                        Console.WriteLine(
                            $"[ControllersHandler] {type.Name}.{method.Name}: {ex.InnerException}");
                        await WriteAsync(context, 500, ex.InnerException.Message);
                        return;
                    }

                    // ④ 契约检查：必须是 IHttpResult
                    if (actionResult is not IHttpResult httpResult)
                    {
                        await WriteAsync(context, 500,
                            "Метод контроллера должен возвращать IHttpResult.");
                        return;
                    }

                    // ⑤ 执行结果（多态：这里不知道也不关心是 HTML 还是 JSON）
                    try
                    {
                        await httpResult.ExecuteAsync(context.Response);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[ControllersHandler] Ошибка записи ответа: {ex}");
                    }
                    finally
                    {
                        Complete(context.Response);   // 唯一收尾点
                    }

                    return;
                }
            }
        }

        // 以上都没命中 → 交给下一环
        if (Next is not null)
        {
            await Next.HandleAsync(context);
        }
    }
    private static async Task WriteAsync(HttpListenerContext context, int statusCode, string body)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(body);

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "text/html; charset=utf-8";
        context.Response.ContentLength64 = bytes.Length;

        await context.Response.OutputStream.WriteAsync(bytes);
        context.Response.Close();
    }
    // 正常路径的唯一收尾点：结果只负责写，关闭集中在这里
    private static void Complete(HttpListenerResponse response)
    {
        try
        {
            response.Close();
        }
        catch (ObjectDisposedException)
        {
            // 已经关过了，忽略
        }
    }
    
    private static async Task<Dictionary<string, string>> ReadInputsAsync(HttpListenerContext context)
    {
        // GET：参数在 URL 里，HttpListener 已经解析并解码好了
        if (context.Request.HttpMethod != "POST")
        {
            return RequestInputParser.FromQuery(context.Request.QueryString);
        }

        // POST：参数在请求体里，自己读 + 解析 + 解码
        using var reader = new StreamReader(
            context.Request.InputStream,
            context.Request.ContentEncoding);

        string body = await reader.ReadToEndAsync();

        return RequestInputParser.ParseFormBody(body);
    }

}

