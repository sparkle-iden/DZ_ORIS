using System.Net.Mail;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Framework.Results;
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
}
