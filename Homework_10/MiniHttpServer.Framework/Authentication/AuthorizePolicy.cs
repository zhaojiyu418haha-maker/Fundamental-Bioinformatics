using System.Reflection;
using MiniHttpServer.Framework.Attributes;

namespace MiniHttpServer.Framework.Authentication;

/// <summary>
/// 根据 [Authorize] 特性判断是否允许执行控制器方法。
/// </summary>
public static class AuthorizePolicy
{
    public static bool Allows(
        Type controllerType,
        MethodInfo method,
        IUserSessionService sessions,
        string? sessionId)
    {
        bool required =
            controllerType.IsDefined(typeof(AuthorizeAttribute), true)
            || method.IsDefined(typeof(AuthorizeAttribute), true);

        if (!required)
        {
            return true;
        }

        return sessions.GetUserId(sessionId).HasValue;
    }
}