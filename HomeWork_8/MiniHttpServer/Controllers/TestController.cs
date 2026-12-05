using System.Net;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Controllers;

[Controller]
public class TestController : BaseController
{
    public TestController(HttpListenerContext context) : base(context) { }

    [Get]
    public IHttpResult Index() =>
        new HtmlResult("<h1>Hello from controller!</h1>");

    [Get]
    public IHttpResult Hello() =>
        new HtmlResult("Hello World!");

    [Get]
    public IHttpResult Info() =>
        new JsonResult(new
        {
            Id = 1,
            Message = "Hello World!",
            Success = true
        });

    [Post]
    public IHttpResult Submit() =>
        new HtmlResult("POST request processed");

    [Get]
    public IHttpResult Details(int id, string name) =>
        new HtmlResult($"ID: {id}, Name: {name}");

    [Post]
    public IHttpResult Echo(string demoUser, string message) =>
        new HtmlResult($"demoUser: {demoUser}, message: {message}");

    [Get]
    public IHttpResult RequestInfo() =>
    Json(new
    {
        method = Context.Request.HttpMethod,
        path = Context.Request.Url!.AbsolutePath,
        userAgent = Context.Request.UserAgent ?? "unknown"
    });
    [Get]
    public IHttpResult Plain() => Text("plain text from controller"); 
}