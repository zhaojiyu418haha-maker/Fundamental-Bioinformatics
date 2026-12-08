using System.Net;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.Repositories;
using MiniHttpServer.Services;

namespace MiniHttpServer.Controllers;

[Controller]
public class AccountController : BaseController
{
    private readonly UserRepository _users;

    public AccountController(HttpListenerContext context) : base(context)
    {
        var settings = ConfigurationManager.Instance.Settings;
        _users = new UserRepository(settings.ConnectionString);
    }

    [Get]
    public IHttpResult Login()
    {
        
        return Page("Account/Login.html", new
        {
            Error = string.Empty
        });
    }

    [Post]
    public async Task<IHttpResult> Login(
        string username,
        string password)
    {
        username = username.Trim();

        if (!System.Text.RegularExpressions.Regex.IsMatch(
        username,
        @"^[A-Za-z0-9_]{3,32}$"))
        {
            return Page("Account/Login.html", new
            {
                Error = "用户名格式不正确：只能使用字母、数字、下划线，长度 3 到 32"
            });
        }

        if (password.Length < 6)
        {
            return Page("Account/Login.html", new
            {
                Error = "密码至少需要 6 位"
            });
        }

        var user = await _users.GetByUsernameAsync(username);

        if (user is null ||
            !PasswordHasher.Verify(password, user.PasswordHash))
        {
            return Page("Account/Login.html", new
            {
                Error = "用户名或密码错误"
            });
        }

        if (!user.Role.Equals("admin", StringComparison.OrdinalIgnoreCase))
        {
            return Page("Account/Login.html", new
            {
                Error = "该账号不是管理员"
            });
        }

        string token = AdminSessionStore.Create(user.Username);

        AdminSessionStore.SetCookie(Context, token);

        return Redirect("/admin");
    }

    [Post]
    public IHttpResult Logout()
    {
        AdminSessionStore.Remove(Context);

        return Redirect("/account/login");
    }
}