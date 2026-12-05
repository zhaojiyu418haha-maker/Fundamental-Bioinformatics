using System.Net;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Framework.Controllers;


public abstract class BaseController
{
    protected BaseController(HttpListenerContext context)
    {
        Context = context;
    }

    protected HttpListenerContext Context { get; }

    protected IHttpResult Html(string html, int statusCode = 200) => new HtmlResult(html, statusCode);
    protected IHttpResult Json(object data, int statusCode = 200) => new JsonResult(data, statusCode);

    protected IHttpResult Text(string text, int statusCode = 200) => new TextResult(text, statusCode);
}