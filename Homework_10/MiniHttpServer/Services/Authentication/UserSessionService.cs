using System.Collections.Concurrent;
using MiniHttpServer.Framework.Authentication;

namespace MiniHttpServer.Services.Authentication;

/// <summary>
/// 基于内存的用户会话管理。
/// </summary>
public sealed class UserSessionService : IUserSessionService
{
    private readonly ConcurrentDictionary<string, SessionInfo> _sessions = new();
    private readonly TimeSpan _lifetime;

    /// <param name="lifetime">
    /// 会话寿命；不传则为 30 分钟。测试中可传 TimeSpan.Zero 造出立即过期的会话。
    /// </param>
    public UserSessionService(TimeSpan? lifetime = null)
    {
        _lifetime = lifetime ?? TimeSpan.FromMinutes(30);
    }

    /// <inheritdoc />
    public string CreateSession(int userId)
    {
        string sessionId = Guid.NewGuid().ToString("N");

        var session = new SessionInfo(
            userId,
            DateTimeOffset.UtcNow.Add(_lifetime));

        if (!_sessions.TryAdd(sessionId, session))
        {
            throw new InvalidOperationException("无法创建唯一的会话。");
        }

        return sessionId;
    }

    /// <inheritdoc />
    public int? GetUserId(string? sessionId)
    {
        if (string.IsNullOrWhiteSpace(sessionId))
        {
            return null;
        }

        if (!_sessions.TryGetValue(sessionId, out SessionInfo? session))
        {
            return null;
        }

        if (session.ExpiresAt <= DateTimeOffset.UtcNow)
        {
            _sessions.TryRemove(sessionId, out _);
            return null;
        }

        return session.UserId;
    }

    /// <inheritdoc />
    public void RemoveSession(string? sessionId)
    {
        if (string.IsNullOrWhiteSpace(sessionId))
        {
            return;
        }

        _sessions.TryRemove(sessionId, out _);
    }

    private sealed record SessionInfo(int UserId, DateTimeOffset ExpiresAt);
}