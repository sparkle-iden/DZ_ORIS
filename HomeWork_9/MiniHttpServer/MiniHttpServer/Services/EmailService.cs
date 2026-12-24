using System.Net.Mail;
using System.Text;
using MiniHttpServer.Framework.Configuration;

namespace MiniHttpServer.Services;

public sealed class EmailService(MailSettings settings) : IEmailService
{
    public async Task SendAsync(string demoUser, string message)
    {
        using var email = new MailMessage(settings.From, settings.To)
        {
            Subject = "ОРИС — тест формы",
            BodyEncoding = Encoding.UTF8,
            BodyTransferEncoding = System.Net.Mime.TransferEncoding.Base64,
            Body = $"Участник: {demoUser}\nСообщение: {message}"
        };
        using var smtp = new SmtpClient(settings.Host, settings.Port);
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        try
        {
            await smtp.SendMailAsync(email, timeout.Token);
        }
        catch (OperationCanceledException ex)
        {
            throw new SmtpException("Тестовый сервер не ответил.", ex);
        }
    }
}
