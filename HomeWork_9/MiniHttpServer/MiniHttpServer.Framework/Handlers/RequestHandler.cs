using System.Net;

namespace MiniHttpServer.Framework.Handlers;

public abstract class RequestHandler
{
    protected RequestHandler? Next { get; private set; }

    public RequestHandler SetNext(RequestHandler next) => Next = next;

    protected Task HandleNextAsync(HttpListenerContext context) =>
        Next?.HandleAsync(context) ?? Task.CompletedTask;

    public abstract Task HandleAsync(HttpListenerContext context);
}
