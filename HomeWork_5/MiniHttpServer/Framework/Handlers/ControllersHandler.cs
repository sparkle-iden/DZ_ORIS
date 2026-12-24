using System.Net;
using System.Reflection;
using System.Text;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Routing;

namespace MiniHttpServer.Framework.Handlers;

public sealed class ControllersHandler(Assembly assembly) : RequestHandler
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

        string message;
        try
        {
            var arguments = await ParameterBinder.ReadAsync(request, method);
            var controller = Activator.CreateInstance(method.ReflectedType!);
            message = method.Invoke(controller, arguments) switch
            {
                string value => value,
                Task<string> task => await task,
                _ => throw new InvalidOperationException("Ожидался текстовый результат.")
            };
        }
        catch (FormatException)
        {
            context.Response.StatusCode = 400;
            message = "Проверьте параметры запроса.";
        }
        catch (System.Net.Mail.SmtpException)
        {
            context.Response.StatusCode = 502;
            message = "Проверьте доступность тестового SMTP-сервера.";
        }

        byte[] bytes = Encoding.UTF8.GetBytes(message);
        context.Response.ContentType = "text/plain; charset=utf-8";
        context.Response.ContentLength64 = bytes.Length;
        await context.Response.OutputStream.WriteAsync(bytes);
    }
}
