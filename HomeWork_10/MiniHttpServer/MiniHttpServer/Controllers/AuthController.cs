using System.Net.Mail;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Authentication;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.Services.Authentication;
using MiniHttpServer.Services;

namespace MiniHttpServer.Controllers;

[Controller]
public sealed class AuthController : BaseController
{
    private readonly IEmailService email = new EmailService(ConfigurationManager.Instance.Settings.Mail);

    [Post]
    public async Task<IHttpResult> SendEmail(string demoUser, string message)
    {
        if (string.IsNullOrWhiteSpace(demoUser) || demoUser.Length > 40 ||
            string.IsNullOrWhiteSpace(message) || message.Length > 200)
            return Json(new { success = false, message = "Проверьте поля формы" }, 400);

        try
        {
            await email.SendAsync(demoUser, message);
            return Json(new { success = true, message = "Сообщение отправлено" });
        }
        catch (SmtpException)
        {
            return Json(new { success = false, message = "Не удалось отправить сообщение" }, 502);
        }
    }

    [Post]
    public IHttpResult Login(string login, string password)
    {
        // Фиксированный локальный пример из практики 10.
        if (login != "student" || password != "test123")
            return Json(new { success = false, message = "Неверный логин или пароль" }, 401);

        SessionService.RemoveSession(Context.Request.Cookies["sessionId"]?.Value);
        string id = SessionService.CreateSession(1);
        SessionCookies.Set(Context, "sessionId", id, UserSessionService.Lifetime);
        return Json(new { success = true, message = "Вход выполнен" });
    }

    [Post]
    public IHttpResult Logout()
    {
        SessionService.RemoveSession(Context.Request.Cookies["sessionId"]?.Value);
        SessionCookies.Set(Context, "sessionId", "", TimeSpan.Zero);
        return Json(new { success = true, message = "Выход выполнен" });
    }
}
