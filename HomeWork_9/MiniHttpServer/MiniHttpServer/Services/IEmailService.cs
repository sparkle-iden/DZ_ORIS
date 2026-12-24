namespace MiniHttpServer.Services;

public interface IEmailService
{
    Task SendAsync(string demoUser, string message);
}
