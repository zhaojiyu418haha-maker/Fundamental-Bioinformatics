namespace MiniHttpServer.Framework.Attributes;

/// <summary>
/// 指明仅允许已通过身份验证的用户执行该控制器方法。
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class AuthorizeAttribute : Attribute
{
}