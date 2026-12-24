using System.Net;
using System.Text;

namespace MiniHttpServer.Framework.Handlers;

public sealed class NotFoundHandler : RequestHandler
{
    public override async Task HandleAsync(HttpListenerContext context)
    {
        var response = context.Response;
        byte[] bytes = Encoding.UTF8.GetBytes("404 Not Found — ресурс не найден");
        response.StatusCode = 404;
        response.ContentType = "text/plain; charset=utf-8";
        response.ContentLength64 = bytes.Length;
        if (context.Request.HttpMethod != "HEAD") await response.OutputStream.WriteAsync(bytes);
    }
}
