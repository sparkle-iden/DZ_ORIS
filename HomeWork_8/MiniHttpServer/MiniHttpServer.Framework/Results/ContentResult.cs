using System.Net;
using System.Text;

namespace MiniHttpServer.Framework.Results;

public abstract class ContentResult(string content, string contentType, int statusCode) : IHttpResult
{
    public int StatusCode { get; } = statusCode;
    public string ContentType { get; } = contentType;
    public byte[] Body { get; } = Encoding.UTF8.GetBytes(content);

    public async Task ExecuteAsync(HttpListenerResponse response, CancellationToken cancellationToken = default)
    {
        response.StatusCode = StatusCode;
        response.ContentType = ContentType;
        response.ContentLength64 = Body.Length;
        await response.OutputStream.WriteAsync(Body, cancellationToken);
    }
}
