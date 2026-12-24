using System.Text;
using System.Text.Json;
using MiniHttpServer.Framework.Results;
using MiniHttpServer.HtmlTemplating;

namespace MiniHttpServer.Framework.UnitTests.Results;

[TestClass]
public sealed class HttpResultTests
{
    [TestMethod]
    public void HtmlResult_DefaultStatus_EncodesUtf8()
    {
        const string html = "<h1>Привет</h1>";

        var result = new HtmlResult(html);

        Assert.AreEqual(200, result.StatusCode);
        Assert.AreEqual("text/html; charset=utf-8", result.ContentType);
        CollectionAssert.AreEqual(Encoding.UTF8.GetBytes(html), result.Body);
    }

    [TestMethod]
    public void JsonResult_CustomStatus_SerializesData()
    {
        var model = new { error = "Нет доступа" };

        var result = new JsonResult(model, 401);

        using var json = JsonDocument.Parse(result.Body);
        Assert.AreEqual(model.error, json.RootElement.GetProperty("error").GetString());
        Assert.AreEqual(401, result.StatusCode);
        Assert.AreEqual("application/json; charset=utf-8", result.ContentType);
    }

    [TestMethod]
    public void PageResult_InjectedRenderer_PassesPathAndModel()
    {
        var page = new PageResult("view.html", "Alex", new FakeRenderer());

        var html = page.Render();

        Assert.AreEqual("view.html: Alex", Encoding.UTF8.GetString(html.Body));
    }

    private sealed class FakeRenderer : IHtmlTemplateRenderer
    {
        public string RenderFromFile(string filePath, object dataModel) => $"{filePath}: {dataModel}";
        public string RenderFromString(string htmlTemplate, object dataModel) => throw new AssertFailedException();
        public string RenderToFile(string inputFilePath, string outputFilePath, object dataModel) =>
            throw new AssertFailedException();
    }
}
