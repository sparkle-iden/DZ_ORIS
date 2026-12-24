namespace MiniHttpServer.Framework.Results;

public sealed class HtmlResult(string html, int statusCode = 200)
    : ContentResult(html, "text/html; charset=utf-8", statusCode);
