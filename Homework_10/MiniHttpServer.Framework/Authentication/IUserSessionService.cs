namespace MiniHttpServer.Framework.Authentication;

/// <summary>
/// 定义用户会话管理的契约。
/// </summary>
public interface IUserSessionService
{
    /// <summary>创建新的用户会话，返回会话标识符。</summary>
    string CreateSession(int userId);

    /// <summary>根据有效会话获取用户标识符；不存在或已过期返回 null。</summary>
    int? GetUserId(string? sessionId);

    /// <summary>结束用户会话。</summary>
    void RemoveSession(string? sessionId);
}