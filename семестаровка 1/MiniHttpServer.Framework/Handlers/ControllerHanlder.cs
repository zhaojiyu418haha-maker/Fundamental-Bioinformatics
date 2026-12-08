using System.Text;                             // Encoding
using System.Net;
using System.Reflection;                       // Assembly / Type
using MiniHttpServer.Framework.Attributes;     // [Controller]
using MiniHttpServer.Framework.Controllers;         // BaseController
using MiniHttpServer.Framework.Results;          // IHttpResult
using MiniHttpServer.Framework.Routing;             // RequestInputParser
           
namespace MiniHttpServer.Framework.Handlers;

public sealed class ControllersHandler : RequestHandler
{
    public override async Task HandleAsync(HttpListenerContext context)
    {
        //假如访问http://localhost:5080/，path得到/,
        string path = context.Request.Url!.AbsolutePath;
        //按照指定字符切分，这里按/切分，上面的/cards被切分为["","cards"]
        //StringSplitOptions.RemoveEmptyEntries意思是去掉所有空元素
        string[] seg = path.Split('/', StringSplitOptions.RemoveEmptyEntries);

        if (seg.Length is 0 or 1 or 2 or 3)
        {
            // URL 第一段作为控制器名：/  -> home   /cards  -> cards  /admin  -> admin
            string controllerName = seg.Length == 0 ? "home" : seg[0];
            //三元判断actionName等于Index
            string actionName = seg.Length <= 1 ? "Index" : seg[^1];

            //Assembly.GetEntryAssembly()获取入口程序集 Assembly.GetExecutingAssembly获取当前运行代码所在程序集
            Assembly controllersAssembly =
                Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly();

            //这句是在调用 ControllerRouteResolver 的静态方法 FindControllers，
            //从程序集里的所有类型中找出与 URL 中控制器名匹配的 Controller 类
            //controllersAssembly.GetTypes()返回当前入口程序集合内的所有类型
            //controllerName等于home，怎么找到控制器的，看ControllerRouteResolver文件第十八行
            //所以外层找控制器
            foreach (Type type in ControllerRouteResolver.FindControllers(
                         controllersAssembly.GetTypes(), controllerName))
            {
                //此处type = typeof(HomeController)
                //actionName等于Index
                //context.Request.HttpMethod等于 get
                //这里FindActions只返回符合标签的方法

                foreach (MethodInfo method in ControllerRouteResolver.FindActions(
                             type, actionName, context.Request.HttpMethod))
                {

                    //把请求里的参数读出来,返回一个字典
                    var inputs = method.GetParameters().Length == 0
                     ? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) 
                     : await ReadInputsAsync(context);



                    // ① 先组装参数；缺参数或类型不对 → 400，直接返回
                    //把 inputs 字典里的字符串，转换成方法需要的参数。
                    //这里调用了ParameterBinder类的TryBind方法
                    //method.GetParameters()得到方法参数信息数组
                    if (!ParameterBinder.TryBind(inputs, method.GetParameters(), out object?[] args, out string error))
                    {
                        await WriteAsync(context, 400, $"400 Bad Request: {error}");
                        return;
                    }

                    // ② 参数齐了，创建实例并调用（把上下文注入控制器）
                    object? instance;
                    try
                    {
                        //创建控制器并调用 就相当于new HomeController(context)
                        //这里instance就等于HomeController的一个对象 这个对象等于HomeController(context)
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
                        //instance等于HomeController(context)  args = 0
                        //调用 Index 方法 如果返回 Task<IHttpResult>，会等待：下面的那个if判断
                        
                        //方法在上文已经定义了，在尾缀只为 / 的情况下 method就是HomeController的Index方法
                        //method这里代表HomeController.Index这个方法
                        //invoke意为调用这个方法，括号里把instance, args作为参数传入
                        //在尾缀只为 / 的情况下 instance为HomeController(context)  arg = 0
                        actionResult = method.Invoke(instance, args);
                        ////逻辑从这走到卡牌编辑器，HomeController 14行
                        
                        //当查询Home控制器环节结束后 进行卡牌控制器查询时 查询未完成时
                        //actionResult得到一个未完成的Task<IHttpResult>下面103行判断等待完成返回结果
                        //完成之后逻辑走到CardsController75行
                        //得到结果 actionResult = RedirectResult(/cards)



                        //这里给Task<IHttpResult>起名为pending
                        if (actionResult is Task<IHttpResult> pending)
                        {
                            actionResult = await pending;
                        }
                        //actionResult等于RedirectResult不是Task<IHttpResult>  跳过
                        //
                    }
                    catch (TargetInvocationException ex) when (ex.InnerException is not null)
                    {
                        Console.WriteLine(
                            $"[ControllersHandler] {type.Name}.{method.Name}: {ex.InnerException}");
                        await WriteAsync(context, 500, ex.InnerException.Message);
                        return;
                    }

                    // ④ 契约检查：必须是 IHttpResult
                    //控制器把 RedirectResult 返回给 Invoke actionResult = RedirectResult
                    //这里检查结果类型
                    //actionResult = RedirectResult 而RedirectResult继承自IHttpResult，不进if
                    if (actionResult is not IHttpResult httpResult)
                    {
                        await WriteAsync(context, 500,
                            "Метод контроллера должен возвращать IHttpResult.");
                        return;
                    }
                    //如果检查没问题，下面执行结果
                    // ⑤ 执行结果（多态：这里不知道也不关心是 HTML 还是 JSON）
                    try
                    {
                        //ControllersHandler 执行结果，转到RedirectResult文件14行
                        //httpResult 是接口变量，实际对象是RedirectResult
                        //125行写了一个判断，actionResult代表RedirectResult(/cards)，
                        //RedirectResult是继承IHttpResult的子类
                        //所以这里判断httpResult就是RedirectResult(/cards)
                        await httpResult.ExecuteAsync(context.Response);//从这往后执行完毕，
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[ControllersHandler] Ошибка записи ответа: {ex}");

                        if (!context.Response.OutputStream.CanWrite)
                        {
                            return;
                        }

                        context.Response.StatusCode = 500;
                        context.Response.ContentType = "text/html; charset=utf-8";

                        byte[] body = Encoding.UTF8.GetBytes(
                            "<h1>500 Internal Server Error</h1>" +
                            "<p>服务器处理请求时发生错误。</p>" +
                            "<p><a href=\"/\">返回主页</a></p>");

                        context.Response.ContentLength64 = body.Length;
                        await context.Response.OutputStream.WriteAsync(body);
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
        //如果请求是 GET：
        //Request.QueryString 是 HttpListener 已经解析好的 Query 参数
        //FromQuery 会遍历所有参数：
        if (context.Request.HttpMethod != "POST")
        {
            return RequestInputParser.FromQuery(context.Request.QueryString);
        }

        // POST：参数在请求体里，自己读 + 解析 + 解码
        //如果请求是 POST，代码会读取请求体
        
        
        //例如表单提交：name=Alex&age=20得到
        //body = "name=Alex&age=20"
        //然后return RequestInputParser.ParseFormBody(body);
        using var reader = new StreamReader(
            //InputStream 是请求体的数据流。
            context.Request.InputStream,

            context.Request.ContentEncoding);
        //ReadToEndAsync 读出完整内容。
        string body = await reader.ReadToEndAsync();

        return RequestInputParser.ParseFormBody(body);
    }

}

