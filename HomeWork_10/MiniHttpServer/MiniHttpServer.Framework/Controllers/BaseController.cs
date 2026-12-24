using System.Net;
using MiniHttpServer.Framework.Authentication;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Framework.Controllers;

public abstract class BaseController
{
    protected HttpListenerContext Context { get; private set; } = null!;

    protected IUserSessionService SessionService { get; private set; } = null!;

    internal void Initialize(HttpListenerContext context, IUserSessionService sessionService)
    {
        Context = context;
        SessionService = sessionService;
    }

    protected static IHttpResult Html(string html, int status = 200) => new HtmlResult(html, status);

    protected static IHttpResult Json(object data, int status = 200) => new JsonResult(data, status);

    protected static IHttpResult Text(string text, int status = 200) => new TextResult(text, status);

    protected static IHttpResult Page(string template, object data) =>
        new PageResult(Path.Combine(AppContext.BaseDirectory, "Templates", template), data);
}
