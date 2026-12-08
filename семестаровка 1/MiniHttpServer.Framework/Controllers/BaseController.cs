using MiniHttpServer.Framework.Results;
using MiniHttpServer.HtmlTemplating;
using System.Net;

namespace MiniHttpServer.Framework.Controllers;


public abstract class BaseController
{
    protected BaseController(HttpListenerContext context)
    {
        Context = context;
    }

    protected HttpListenerContext Context { get; }

    public static IHtmlTemplateRenderer TemplateRenderer { get; set; } = new HtmlTemplateRenderer();
    protected IHttpResult Html(string html, int statusCode = 200) => new HtmlResult(html, statusCode);
    protected IHttpResult Json(object data, int statusCode = 200) => new JsonResult(data, statusCode);

    protected IHttpResult Text(string text, int statusCode = 200) => new TextResult(text, statusCode);

    //它没有立刻读取模板。它只是创建：
    //PageResult保存模板路径 数据模型 模板渲染器
    protected IHttpResult Page(string templatePath, object dataModel)
        => new PageResult(templatePath, dataModel, TemplateRenderer);
    //PageResult将数据传递给模板引擎PageResult文件第16行
    //这步走完回到ControllersHandler

    //这里返回值写IHttpResult表示 Redirect 方法返回一个 HTTP 结果，返回RedirectResult(/cards)给16行同时定义
    //Redirect意思是重定向
    protected IHttpResult Redirect(string location)
    => new RedirectResult(location);
}