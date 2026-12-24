using System.Data.Common;
using MiniHttpServer.Data;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.Models;
using MiniHttpServer.ORM;

namespace MiniHttpServer.Controllers;

[Controller]
public sealed class UserController : BaseController
{
    [Get]
    [Authorize]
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
    public async Task<IHttpResult> List()
    {
        try
        {
            var database = Database.FromSettings(ConfigurationManager.Instance.Settings);
            IOrmContext orm = database.CreateContext();
            var users = await orm.GetAllAsync<User>("Users");
            return Page("User/List.html", new { Users = users });
        }
        catch (DbException)
        {
            return Text("База недоступна. Проверьте подключение и таблицу Users.", 503);
        }
    }
}
