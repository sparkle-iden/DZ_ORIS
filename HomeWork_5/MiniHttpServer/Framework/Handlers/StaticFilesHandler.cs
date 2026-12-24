using System.Net;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.Framework.Content;

namespace MiniHttpServer.Framework.Handlers;

public sealed class StaticFilesHandler : RequestHandler
{
    public override async Task HandleAsync(HttpListenerContext context)
    {
        string root = ConfigurationManager.Instance.Settings.StaticRoot;
        if (!await StaticFile.TrySendAsync(context, root))
            await HandleNextAsync(context);
    }
}
