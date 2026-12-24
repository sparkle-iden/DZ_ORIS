using MiniHttpServer.Controllers;
using MiniHttpServer.Data;
using MiniHttpServer.Framework;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Handlers;
using MiniHttpServer.Services;
using MiniHttpServer.Services.Authentication;

Console.OutputEncoding = new System.Text.UTF8Encoding(false);
if (args is ["--smtp"])
{
    await TestSmtpServer.RunAsync(ConfigurationManager.Instance.Settings.Mail.Port);
    return;
}

var database = Database.FromSettings(ConfigurationManager.Instance.Settings);
await database.InitializeDemoAsync();

var log = new LoggingHandler();
var files = new StaticFilesHandler();
log.SetNext(files)
   .SetNext(new ControllersHandler(typeof(TestController).Assembly, new UserSessionService()))
   .SetNext(new NotFoundHandler());

using var server = new HttpServer(log);
var listening = server.Start();
while (!listening.IsCompleted)
{
    var command = Console.ReadLine();
    if (command is null) break;
    if (string.Equals(command.Trim(), "stop", StringComparison.OrdinalIgnoreCase))
    {
        server.Stop();
        break;
    }
}
await listening;
