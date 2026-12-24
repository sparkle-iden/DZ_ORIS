namespace MiniHttpServer.Framework.Results;

public sealed class TextResult(string text, int statusCode = 200)
    : ContentResult(text, "text/plain; charset=utf-8", statusCode);
