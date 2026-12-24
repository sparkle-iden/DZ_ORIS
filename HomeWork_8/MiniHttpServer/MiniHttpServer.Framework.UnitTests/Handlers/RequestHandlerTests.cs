using System.Net;
using MiniHttpServer.Framework.Handlers;

namespace MiniHttpServer.Framework.UnitTests.Handlers;

[TestClass]
public sealed class RequestHandlerTests
{
    private sealed class Probe(bool handled) : RequestHandler
    {
        public bool Visited { get; private set; }

        public override Task HandleAsync(HttpListenerContext context)
        {
            Visited = true;
            return handled ? Task.CompletedTask : HandleNextAsync(context);
        }
    }

    [TestMethod]
    public async Task HandleAsync_FirstMatch_StopsChain()
    {
        var first = new Probe(false);
        var second = new Probe(true);
        var last = new Probe(false);
        first.SetNext(second).SetNext(last);

        // Пробным обработчикам не нужен сетевой контекст.
        await first.HandleAsync(null!);

        Assert.IsTrue(second.Visited);
        Assert.IsFalse(last.Visited);
    }
}
