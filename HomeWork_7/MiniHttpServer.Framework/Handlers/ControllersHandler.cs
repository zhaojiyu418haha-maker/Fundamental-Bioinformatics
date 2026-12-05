using System.Text;                             // Encoding
using System.Net;
using System.Reflection;                       // Assembly / Type
using MiniHttpServer.Framework.Attributes;     // [Controller]
using MiniHttpServer.Framework.Controllers;         // BaseController
using MiniHttpServer.Framework.Results;             // IHttpResult
namespace MiniHttpServer.Framework.Handlers;

public sealed class ControllersHandler : RequestHandler
{
    public override async Task HandleAsync(HttpListenerContext context)
    {
        string path = context.Request.Url!.AbsolutePath;
        string[] seg = path.Split('/', StringSplitOptions.RemoveEmptyEntries);

        if (seg.Length == 2)
        {
            Assembly controllersAssembly = Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly();
            foreach (Type type in controllersAssembly.GetTypes())
            {
                if (!type.IsClass || type.IsAbstract) continue;
                if (type.GetCustomAttribute<ControllerAttribute>() is null) continue;

                string controllerName = type.Name.EndsWith("Controller", StringComparison.OrdinalIgnoreCase)
                    ? type.Name[..^"Controller".Length]
                    : type.Name;

                if (!controllerName.Equals(seg[0], StringComparison.OrdinalIgnoreCase)) continue;

                // 找到控制器后，在它里面找方法
                foreach (MethodInfo method in type.GetMethods())
                {
                    if (!method.Name.Equals(seg[1], StringComparison.OrdinalIgnoreCase)) continue;

                    bool allowed = context.Request.HttpMethod == "GET"
                        ? method.GetCustomAttribute<GetAttribute>() is not null
                        : method.GetCustomAttribute<PostAttribute>() is not null;

                    if (!allowed) continue;
                    var inputs = await ReadInputsAsync(context);
                    // ① 先组装参数；缺参数或类型不对 → 400，直接返回
                    if (!TryBuildArguments(inputs, method, out object?[] args, out string error))
                    {
                        await WriteAsync(context, 400, $"400 Bad Request: {error}");
                        return;
                    }

                    // ② 参数齐了，创建实例并调用（把上下文注入控制器）
                    object? instance;
                    try
                    {
                        instance = Activator.CreateInstance(type, context);
                    }
                    catch (Exception ex) when (ex is MissingMethodException or TargetInvocationException)
                    {
                        await WriteAsync(context, 500,
                            "Контроллер должен иметь конструктор с параметром HttpListenerContext.");
                        return;
                    }

                    if (instance is not BaseController)
                    {
                        await WriteAsync(context, 500,
                            "Контроллер должен наследоваться от BaseController.");
                        return;
                    }

                    // ③ 通过反射调用方法，拆开 TargetInvocationException
                    object? actionResult;
                    try
                    {
                        actionResult = method.Invoke(instance, args);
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
    private static bool TryBuildArguments(
    IReadOnlyDictionary<string, string> inputs,
    MethodInfo method,
    out object?[] args,
    out string error)
    {
        ParameterInfo[] parameters = method.GetParameters();
        args = new object?[parameters.Length];
        error = "";

        for (int i = 0; i < parameters.Length; i++)
        {
            ParameterInfo p = parameters[i];
            string name = p.Name ?? $"arg{i}";

            inputs.TryGetValue(name, out string? raw);

            if (raw is null)
            {
                error = $"缺少参数: {name}";
                return false;
            }

            if (p.ParameterType == typeof(string))
            {
                args[i] = raw;
                continue;
            }

            try
            {
                args[i] = Convert.ChangeType(raw, p.ParameterType);
            }
            catch (Exception)
            {
                error = $"参数 {name} 的值 '{raw}' 不是合法的 {p.ParameterType.Name}";
                return false;
            }
        }

        return true;
    }
    private static async Task<Dictionary<string, string>> ReadInputsAsync(HttpListenerContext context)
    {
        var inputs = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        // GET：参数在 URL 里，HttpListener 已经解析并解码好了
        if (context.Request.HttpMethod != "POST")
        {
            foreach (string? key in context.Request.QueryString.AllKeys)
            {
                if (key is not null)
                {
                    inputs[key] = context.Request.QueryString[key] ?? "";
                }
            }

            return inputs;
        }

        // POST：参数在请求体里，自己读 + 解析 + 解码
        using var reader = new StreamReader(
            context.Request.InputStream,
            context.Request.ContentEncoding);

        string body = await reader.ReadToEndAsync();

        foreach (string pair in body.Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            int eq = pair.IndexOf('=');

            if (eq < 0)
            {
                inputs[Decode(pair)] = "";
            }
            else
            {
                inputs[Decode(pair[..eq])] = Decode(pair[(eq + 1)..]);
            }
        }

        return inputs;
    }

    private static string Decode(string value) =>
        Uri.UnescapeDataString(value.Replace('+', ' '));

}