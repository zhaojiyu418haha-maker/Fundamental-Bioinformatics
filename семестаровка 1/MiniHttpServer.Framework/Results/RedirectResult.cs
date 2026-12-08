using System.Net;

namespace MiniHttpServer.Framework.Results;

public sealed class RedirectResult : IHttpResult
{
    private readonly string _location;

    public RedirectResult(string location)
    {
        _location = location;
    }

    public Task ExecuteAsync(
        HttpListenerResponse response,
        CancellationToken cancellationToken = default)
    {
        response.StatusCode = 302;
        response.RedirectLocation = _location;
        response.ContentLength64 = 0;

        return Task.CompletedTask;
    }
}