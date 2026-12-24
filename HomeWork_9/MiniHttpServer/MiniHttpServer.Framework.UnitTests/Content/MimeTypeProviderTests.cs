using MiniHttpServer.Framework.Content;

namespace MiniHttpServer.Framework.UnitTests.Content;

[TestClass]
public sealed class MimeTypeProviderTests
{
    [DataTestMethod]
    [DataRow("file.HTML", "text/html; charset=utf-8")]
    [DataRow("theme.css", "text/css; charset=utf-8")]
    [DataRow("site.js", "text/javascript; charset=utf-8")]
    [DataRow("logo.svg", "image/svg+xml")]
    [DataRow("image.png", "image/png")]
    [DataRow("font.woff2", "font/woff2")]
    [DataRow("file.unknown", "application/octet-stream")]
    public void GetMimeType_Extension_ReturnsContentType(string name, string expected)
    {
        var actual = MimeTypeProvider.GetMimeType(name);

        Assert.AreEqual(expected, actual);
    }

    [DataTestMethod]
    [DataRow("/../settings.json")]
    [DataRow("/%2e%2e%2fsettings.json")]
    [DataRow("/..%5csettings.json")]
    public void Resolve_OutsideDirectory_ReturnsNull(string url)
    {
        string root = AppContext.BaseDirectory;

        var result = StaticFile.Resolve(root, url);

        Assert.IsNull(result);
    }
}
