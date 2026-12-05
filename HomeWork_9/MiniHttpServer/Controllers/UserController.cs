using System.Net;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.ORM;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Models;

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
    public async Task<IHttpResult> List()
    {
        ServerSettings settings = ConfigurationManager.Instance.Settings;

        IOrmContext orm = new OrmContext(settings.ConnectionString);

        IReadOnlyList<User> users = await orm.GetAllAsync<User>("users");

        return Page("User/List.html", new
        {
            Total = users.Count,
            HasUsers = users.Count > 0,
            Users = users
        });
    }
}
