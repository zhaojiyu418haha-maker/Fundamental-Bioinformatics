using MiniHttpServer.Framework.Authentication;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.HtmlTemplating;
using System.Net;

namespace MiniHttpServer.Framework.Controllers;

public abstract class BaseController
{
    protected HttpListenerContext Context { get; private set; } = null!;

    protected IUserSessionService SessionService { get; private set; } = null!;

    /// <summary>为当前请求初始化控制器。</summary>
    public void Initialize(
        HttpListenerContext context,
        IUserSessionService sessionService)
    {
        Context = context;
        SessionService = sessionService;
    }

    public static IHtmlTemplateRenderer TemplateRenderer { get; set; }
        = new HtmlTemplateRenderer();

    protected IHttpResult Html(string html, int statusCode = 200)
        => new HtmlResult(html, statusCode);

    protected IHttpResult Json(object data, int statusCode = 200)
        => new JsonResult(data, statusCode);

    protected IHttpResult Text(string text, int statusCode = 200)
        => new TextResult(text, statusCode);

    protected IHttpResult Page(string templatePath, object dataModel)
        => new PageResult(templatePath, dataModel, TemplateRenderer);
}