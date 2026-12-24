using System.Net;
using System.Reflection;
using MiniHttpServer.Framework.Authentication;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.Framework.Routing;

namespace MiniHttpServer.Framework.Handlers;

public sealed class ControllersHandler(Assembly assembly, IUserSessionService sessions) : RequestHandler
{
    private readonly RouteTable routes = new(assembly);

    public override async Task HandleAsync(HttpListenerContext context)
    {
        var request = context.Request;
        var method = routes.Find(request.HttpMethod, ConfigurationManager.Instance.Settings.RequestPath(request.Url!));
        if (method is null)
        {
            await HandleNextAsync(context);
            return;
        }

        var sessionId = request.Cookies["sessionId"]?.Value;
        if (!AccessPolicy.IsAuthorized(method, sessionId, sessions))
        {
            await new JsonResult(new { success = false, message = "Требуется вход" }, 401)
                .ExecuteAsync(context.Response);
            return;
        }

        object?[] arguments;
        try
        {
            arguments = await ParameterBinder.ReadAsync(request, method);
        }
        catch (FormatException)
        {
            await new JsonResult(new { success = false, message = "Проверьте параметры запроса" }, 400)
                .ExecuteAsync(context.Response);
            return;
        }

        var controller = Activator.CreateInstance(method.ReflectedType!) as BaseController
            ?? throw new InvalidOperationException("Контроллер должен наследовать BaseController.");
        controller.Initialize(context, sessions);
        var result = method.Invoke(controller, arguments) switch
        {
            IHttpResult value => value,
            Task<IHttpResult> task => await task,
            _ => throw new InvalidOperationException("Неверный тип результата контроллера.")
        };
        await result.ExecuteAsync(context.Response);
    }
}
