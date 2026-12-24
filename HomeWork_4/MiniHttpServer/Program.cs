using MiniHttpServer.Framework;
using MiniHttpServer.Framework.Handlers;

var log = new LoggingHandler();
var files = new StaticFilesHandler();
log.SetNext(files)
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
