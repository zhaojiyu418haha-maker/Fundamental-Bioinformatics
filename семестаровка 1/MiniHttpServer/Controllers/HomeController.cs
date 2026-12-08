using System.Net;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Controllers;

[Controller]
public class HomeController : BaseController
{
    public HomeController(HttpListenerContext context) : base(context) { }

    [Get]
    public IHttpResult Index()
    //受到ControllerHanlder第95行的调用之后在这里调用Redirect
    //等待其返回RedirectResult(/cards)
    //然后index这个方法把RedirectResult(/cards)返回给ControllerHanlder第95行
    {
        return Redirect("/cards");
    }
}