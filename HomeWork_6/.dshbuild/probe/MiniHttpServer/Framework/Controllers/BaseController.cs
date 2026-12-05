using System.Net;

namespace MiniHttpServer.Framework.Controllers;

public abstract class BaseController
{
    protected BaseController(HttpListenerContext context)
    {
        Context = context;
    }

    protected HttpListenerContext Context { get; }
}