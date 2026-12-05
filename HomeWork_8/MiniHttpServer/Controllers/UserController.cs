using System.Net;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Controllers;

[Controller]
public class UserController : BaseController
{
    public UserController(HttpListenerContext context) : base(context) { }

    [Get]
    public IHttpResult Profile()
    {
        var user = new
        {
            Name = "Alex",
            Age = 20,
            Email = "alex@example.com",
            IsActive = true,
            Address = new { City = "Москва" }
        };

        return Page("User/Profile.html", user);
    }

    [Get]
    public IHttpResult List()
    {
        var users = new[]
        {
            new { Name = "Alex",  Age = 20, IsActive = true  },
            new { Name = "Maria", Age = 22, IsActive = false },
            new { Name = "Ivan",  Age = 19, IsActive = true  }
        };

        return Page("User/List.html", new
        {
            Total = users.Length,
            HasUsers = users.Length > 0,
            Users = users
        });
    }
}
