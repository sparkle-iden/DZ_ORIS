using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Controllers;

[Controller]
public sealed class UserController : BaseController
{
    [Get]
    public IHttpResult Profile()
    {
        var user = new { Name = "Alex", Age = 20, Email = "alex@example.com", IsActive = true };
        var courses = new[]
        {
            new { Name = "HTTP и маршрутизация", Completed = true },
            new { Name = "HTML-шаблонизатор", Completed = true },
            new { Name = "Модульное тестирование", Completed = false }
        };
        return Page("User/Profile.html", new { User = user, Courses = courses });
    }

    [Get]
    public IHttpResult List()
    {
        var users = new[]
        {
            new { Name = "Alex", Age = 20, Email = "alex@example.com" },
            new { Name = "Maria", Age = 21, Email = "maria@example.com" }
        };
        return Page("User/List.html", new { Users = users });
    }
}
