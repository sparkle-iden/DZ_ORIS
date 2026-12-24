using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Controllers;

[Controller]
public sealed class TestController : BaseController
{
    [Get]
    public IHttpResult Index() => Html("<h1>Hello from controller!</h1>");

    [Get]
    public IHttpResult Hello() => Text("Hello World!");

    [Post]
    public IHttpResult Submit() => Text("POST request processed");

    [Get]
    public IHttpResult Details(int id, string name) => Text($"ID: {id}, Name: {name}");

    [Get]
    public IHttpResult Info() => Json(new { Name = "Student", Course = "ORIS" });

    [Get]
    public IHttpResult RequestInfo()
    {
        var request = Context.Request;
        return Json(new
        {
            method = request.HttpMethod,
            path = request.Url!.AbsolutePath,
            userAgent = request.UserAgent
        });
    }
}
