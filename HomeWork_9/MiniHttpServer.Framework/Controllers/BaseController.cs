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

    protected IHttpResult Page(string templatePath, object dataModel)
        => new PageResult(templatePath, dataModel, TemplateRenderer);
}