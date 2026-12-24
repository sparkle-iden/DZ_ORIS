using System.Collections.Concurrent;
using MiniHttpServer.Framework.Authentication;

namespace MiniHttpServer.Services.Authentication;

public sealed class UserSessionService(TimeProvider? timeProvider = null) : IUserSessionService
{
    private sealed record Session(int UserId, DateTimeOffset ExpiresAt);

    private readonly ConcurrentDictionary<string, Session> sessions = new();
    private readonly TimeProvider clock = timeProvider ?? TimeProvider.System;
    public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(30);

    public string CreateSession(int userId)
    {
        var now = clock.GetUtcNow();
        foreach (var item in sessions)
            if (item.Value.ExpiresAt <= now) sessions.TryRemove(item.Key, out _);

        string id = Guid.NewGuid().ToString("N");
        sessions[id] = new Session(userId, now + Lifetime);
        return id;
    }

    public int? GetUserId(string? sessionId)
    {
        if (string.IsNullOrWhiteSpace(sessionId) || !sessions.TryGetValue(sessionId, out var session))
            return null;
        if (session.ExpiresAt > clock.GetUtcNow()) return session.UserId;
        RemoveSession(sessionId);
        return null;
    }

    public void RemoveSession(string? sessionId)
    {
        if (!string.IsNullOrWhiteSpace(sessionId)) sessions.TryRemove(sessionId, out _);
    }
}
