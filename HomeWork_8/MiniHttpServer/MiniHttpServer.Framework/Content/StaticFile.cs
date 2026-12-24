using MiniHttpServer.Framework.Configuration;
using System.Net;

namespace MiniHttpServer.Framework.Content;

public static class StaticFile
{
    public static string? Resolve(string root, string urlPath)
    {
        string path = Uri.UnescapeDataString(urlPath).TrimStart('/');
        if (path.Length == 0 || path.EndsWith('/')) path += "index.html";

        var parts = path.Split('/');
        if (parts[0].Equals("Search", StringComparison.OrdinalIgnoreCase))
            parts[0] = "SearcherFinder";
        string current = Path.GetFullPath(root);
        foreach (string part in parts)
        {
            // Проверяем каждый сегмент, включая ссылки на каталоги вне static.
            if (part is "" or "." or ".." || part.Contains('\\') || part.Contains(':')
                || part.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                return null;
            current = Path.Combine(current, part);
            if (!Path.Exists(current) || File.GetAttributes(current).HasFlag(FileAttributes.ReparsePoint))
                return null;
        }
        return File.Exists(current) ? current : null;
    }

    public static async Task<bool> TrySendAsync(HttpListenerContext context, string root)
    {
        var request = context.Request;
        if (request.HttpMethod is not ("GET" or "HEAD")) return false;
        var settings = ConfigurationManager.Instance.Settings;
        var urlPath = settings.RequestPath(request.Url!);
        if (urlPath == "/" || urlPath is "/Search" or "/SearcherFinder" or "/Satisfactory" or "/Steam")
        {
            string destination = urlPath == "/" ? "SearcherFinder/" : urlPath.TrimStart('/') + "/";
            context.Response.Redirect(settings.Prefix + destination);
            return true;
        }
        string? path = Resolve(root, urlPath);
        if (path is null) return false;

        await using var file = File.OpenRead(path);
        var response = context.Response;
        response.StatusCode = 200;
        response.Headers["Server"] = "MiniHttpServer";
        response.ContentType = MimeTypeProvider.GetMimeType(path);
        response.ContentLength64 = file.Length;
        if (request.HttpMethod != "HEAD") await file.CopyToAsync(response.OutputStream);
        return true;
    }
}
