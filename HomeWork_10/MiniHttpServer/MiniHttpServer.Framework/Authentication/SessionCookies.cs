using System.Net;

namespace MiniHttpServer.Framework.Authentication;

public static class SessionCookies
{
    // HttpListener.SetCookie может потерять HttpOnly при сериализации.
    public static void Set(HttpListenerContext context, string name, string value, TimeSpan lifetime)
    {
        string header = BuildHeader(name, value, lifetime, context.Request.IsSecureConnection);
        context.Response.AppendHeader("Set-Cookie", header);
    }

    public static string BuildHeader(string name, string value, TimeSpan lifetime, bool secure)
    {
        if (string.IsNullOrEmpty(name) || !name.All(char.IsAsciiLetterOrDigit))
            throw new ArgumentException("Некорректное имя Cookie.", nameof(name));
        long seconds = Math.Max(0, (long)lifetime.TotalSeconds);
        return $"{name}={Uri.EscapeDataString(value)}; Path=/; Max-Age={seconds}; HttpOnly; SameSite=Lax"
            + (secure ? "; Secure" : "");
    }
}
