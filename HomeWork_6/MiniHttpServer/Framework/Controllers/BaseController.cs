using System.Net;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Framework.Controllers;

public abstract class BaseController
{
    protected HttpListenerContext Context { get; private set; } = null!;

    internal void Initialize(HttpListenerContext context) => Context = context;

    protected static IHttpResult Html(string html, int status = 200) => new HtmlResult(html, status);

    protected static IHttpResult Json(object data, int status = 200) => new JsonResult(data, status);

    protected static IHttpResult Text(string text, int status = 200) => new TextResult(text, status);
}
