using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Routing;

namespace MiniHttpServer.Framework.UnitTests.Routing;

[Controller]
public sealed class ExampleController
{
    [Get]
    public string Details(int id, string name) => $"{id}: {name}";

    [Post]
    public string Save() => "ok";

    public string Hidden() => "private";
}

public sealed class OtherController
{
    [Get]
    public string Test() => "unregistered";
}

[TestClass]
public sealed class RouteTableTests
{
    [DataTestMethod]
    [DataRow("GET", "/EXAMPLE/details/", "Details")]
    [DataRow("POST", "/example/save", "Save")]
    [DataRow("POST", "/example/details", null)]
    [DataRow("GET", "/example/save", null)]
    [DataRow("GET", "/example/hidden", null)]
    [DataRow("GET", "/other/test", null)]
    [DataRow("GET", "/missing", null)]
    public void Find_RespectsControllerAndActionAttributes(string verb, string path, string? expected)
    {
        var routes = new RouteTable(typeof(ExampleController).Assembly);

        var action = routes.Find(verb, path);

        Assert.AreEqual(expected, action?.Name);
    }
}
