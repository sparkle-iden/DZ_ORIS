using System.Collections.Specialized;
using System.Reflection;
using MiniHttpServer.Framework.Routing;

namespace MiniHttpServer.Framework.UnitTests.Routing;

[TestClass]
public sealed class ParameterBinderTests
{
    private static readonly MethodInfo Action = typeof(ExampleController).GetMethod("Details")!;

    [TestMethod]
    public void Bind_Query_UsesParameterNamesAndTypes()
    {
        var query = new NameValueCollection { ["name"] = "Alex", ["id"] = "15" };

        var result = ParameterBinder.Bind(Action, query);

        CollectionAssert.AreEqual(new object[] { 15, "Alex" }, result);
    }

    [TestMethod]
    public void Bind_Form_DecodesEscapedValues()
    {
        const string body = "id=10&name=A+B%26C%3D%2B";

        var args = ParameterBinder.Bind(Action, ParameterBinder.ParseForm(body));

        CollectionAssert.AreEqual(new object[] { 10, "A B&C=+" }, args);
    }

    [DataTestMethod]
    [DataRow("id=abc&name=A")]
    [DataRow("id=10000000000000&name=A")]
    [DataRow("id=1")]
    [DataRow("name=A&id=1&id=2")]
    [DataRow("name=+&id=1")]
    public void Bind_BadInput_RejectsRequest(string body)
    {
        var fields = ParameterBinder.ParseForm(body);

        Assert.ThrowsException<FormatException>(() => ParameterBinder.Bind(Action, fields));
    }
}
