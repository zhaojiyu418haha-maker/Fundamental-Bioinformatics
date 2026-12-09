using System.Net;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Controllers;

[Controller]
public class CookieController : BaseController
{
    private const string CookieName = "testCookie";

    

    [Get]
    public IHttpResult Set()
    {
        var cookie = new Cookie(CookieName, "HelloWorld", "/")
        {
            HttpOnly = true,
            Expires = DateTime.UtcNow.AddMinutes(30)
        };

        Context.Response.SetCookie(cookie);
        return Html("<h1>Cookie 已设置</h1>");
    }

    [Get]
    public IHttpResult Get()
    {
        string? value = Context.Request.Cookies[CookieName]?.Value;
        return Json(new { Value = value });
    }

    [Get]
    public IHttpResult Delete()
    {
        var cookie = new Cookie(CookieName, string.Empty, "/")
        {
            Expires = DateTime.UtcNow.AddDays(-1)
        };

        Context.Response.SetCookie(cookie);
        return Html("<h1>Cookie 已删除</h1>");
    }
}