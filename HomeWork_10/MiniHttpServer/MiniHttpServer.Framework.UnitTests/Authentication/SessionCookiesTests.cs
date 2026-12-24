using MiniHttpServer.Framework.Authentication;

namespace MiniHttpServer.Framework.UnitTests.Authentication;

[TestClass]
public sealed class SessionCookiesTests
{
    [TestMethod]
    public void BuildHeader_OverHttps_UsesSecurityFlagsAndLifetime()
    {
        var lifetime = TimeSpan.FromMinutes(30);

        var header = SessionCookies.BuildHeader("sessionId", "abc", lifetime, true);

        Assert.AreEqual("sessionId=abc; Path=/; Max-Age=1800; HttpOnly; SameSite=Lax; Secure", header);
    }

    [TestMethod]
    public void BuildHeader_Delete_ExpiresImmediately()
    {
        var header = SessionCookies.BuildHeader("sessionId", "", TimeSpan.Zero, false);

        Assert.AreEqual("sessionId=; Path=/; Max-Age=0; HttpOnly; SameSite=Lax", header);
    }
}
