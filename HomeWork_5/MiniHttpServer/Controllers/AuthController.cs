using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Services;

namespace MiniHttpServer.Controllers;

[Controller]
public sealed class AuthController
{
    private readonly IEmailService email = new EmailService(ConfigurationManager.Instance.Settings.Mail);

    [Post]
    public async Task<string> SendEmail(string demoUser, string message)
    {
        if (string.IsNullOrWhiteSpace(demoUser) || demoUser.Length > 40 ||
            string.IsNullOrWhiteSpace(message) || message.Length > 200)
            throw new FormatException();

        await email.SendAsync(demoUser, message);
        return "Сообщение отправлено";
    }
}
