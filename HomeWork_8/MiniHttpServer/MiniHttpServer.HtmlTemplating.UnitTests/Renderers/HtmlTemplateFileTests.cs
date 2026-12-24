namespace MiniHttpServer.HtmlTemplating.UnitTests.Renderers;

[TestClass]
public sealed class HtmlTemplateFileTests
{
    private readonly HtmlTemplateRenderer renderer = new();
    private readonly DirectoryInfo folder = Directory.CreateTempSubdirectory("oris-");

    [TestCleanup]
    public void Cleanup() => folder.Delete(recursive: true);

    [TestMethod]
    public void RenderFromFile_Template_ReadsUtf8()
    {
        var input = Path.Combine(folder.FullName, "template.html");
        File.WriteAllText(input, "Привет, ${Name}!");

        string html = renderer.RenderFromFile(input, new { Name = "Аня" });

        Assert.AreEqual("Привет, Аня!", html);
    }

    [TestMethod]
    public void RenderToFile_Template_SavesReturnedHtml()
    {
        var input = Path.Combine(folder.FullName, "template.html");
        var output = Path.Combine(folder.FullName, "page.html");
        File.WriteAllText(input, "<p>${Name}</p>");

        string html = renderer.RenderToFile(input, output, new { Name = "Alex" });

        Assert.AreEqual("<p>Alex</p>", html);
        Assert.AreEqual(html, File.ReadAllText(output));
    }
}
