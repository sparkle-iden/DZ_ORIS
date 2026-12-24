using MiniHttpServer;

using var server = new HttpServer();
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
