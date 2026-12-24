using MiniHttpServer.Framework.Authentication;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Controllers;

[Controller]
public sealed class CookieController : BaseController
{
    [Get]
    public IHttpResult Set()
    {
        SessionCookies.Set(Context, "testCookie", "HelloWorld", TimeSpan.FromMinutes(30));
        return Html("<h1>Cookie установлена</h1>");
    }

    [Get]
    public IHttpResult Get() => Json(new { Value = Context.Request.Cookies["testCookie"]?.Value });

    [Get]
    public IHttpResult Delete()
    {
        SessionCookies.Set(Context, "testCookie", "", TimeSpan.Zero);
        return Html("<h1>Cookie удалена</h1>");
    }
}
