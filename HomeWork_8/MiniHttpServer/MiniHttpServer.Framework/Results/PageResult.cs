using System.Net;
using MiniHttpServer.HtmlTemplating;

namespace MiniHttpServer.Framework.Results;

public sealed class PageResult(string path, object model, IHtmlTemplateRenderer? renderer = null) : IHttpResult
{
    private readonly IHtmlTemplateRenderer templates = renderer ?? new HtmlTemplateRenderer();

    public HtmlResult Render() => new(templates.RenderFromFile(path, model));

    public Task ExecuteAsync(HttpListenerResponse response, CancellationToken cancellationToken = default) =>
        Render().ExecuteAsync(response, cancellationToken);
}
