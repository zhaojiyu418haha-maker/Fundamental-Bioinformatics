using System.Collections.Concurrent;
using System.Net;
using System.Security.Cryptography;

namespace MiniHttpServer.Services;

public static class AdminSessionStore
{
    private const string CookieName = "bg_admin";
    private static readonly TimeSpan Lifetime = TimeSpan.FromHours(8);

    private static readonly ConcurrentDictionary<string, SessionEntry> Sessions =
        new(StringComparer.Ordinal);

    private sealed record SessionEntry(
        string Username,
        DateTimeOffset ExpiresAt);

    public static string Create(string username)
    {
        string token = Convert.ToBase64String(
                RandomNumberGenerator.GetBytes(32))
            .Replace("+", "-")
            .Replace("/", "_")
            .TrimEnd('=');

        Sessions[token] = new SessionEntry(
            username,
            DateTimeOffset.UtcNow.Add(Lifetime));

        return token;
    }

    public static bool TryGet(
        HttpListenerContext context,
        out string username)
    {
        username = string.Empty;

        string? token = context.Request.Cookies[CookieName]?.Value;

        if (string.IsNullOrWhiteSpace(token))
        {
            return false;
        }

        if (!Sessions.TryGetValue(token, out SessionEntry? entry))
        {
            return false;
        }

        if (entry.ExpiresAt <= DateTimeOffset.UtcNow)
        {
            Sessions.TryRemove(token, out _);
            return false;
        }

        username = entry.Username;
        return true;
    }

    public static void SetCookie(
        HttpListenerContext context,
        string token)
    {
        context.Response.AppendHeader(
            "Set-Cookie",
            $"{CookieName}={token}; Path=/; HttpOnly; SameSite=Lax; Max-Age={(int)Lifetime.TotalSeconds}");
    }

    public static void Remove(HttpListenerContext context)
    {
        string? token = context.Request.Cookies[CookieName]?.Value;

        if (!string.IsNullOrWhiteSpace(token))
        {
            Sessions.TryRemove(token, out _);
        }

        context.Response.AppendHeader(
            "Set-Cookie",
            $"{CookieName}=; Path=/; HttpOnly; SameSite=Lax; Max-Age=0");
    }
}