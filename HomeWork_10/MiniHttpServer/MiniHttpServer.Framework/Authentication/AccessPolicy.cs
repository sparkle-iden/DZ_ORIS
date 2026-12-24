using System.Reflection;
using MiniHttpServer.Framework.Attributes;

namespace MiniHttpServer.Framework.Authentication;

public static class AccessPolicy
{
    public static bool IsAuthorized(MethodInfo method, string? sessionId, IUserSessionService sessions)
    {
        bool needsSession = method.IsDefined(typeof(AuthorizeAttribute), true)
            || method.ReflectedType!.IsDefined(typeof(AuthorizeAttribute), true);

        return !needsSession || sessions.GetUserId(sessionId).HasValue;
    }
}
