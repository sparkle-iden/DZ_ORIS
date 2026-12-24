using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Authentication;

namespace MiniHttpServer.Framework.UnitTests.Authentication;

[TestClass]
public sealed class AccessPolicyTests
{
    private sealed class PublicController
    {
        public void Index() { }

        [Authorize]
        public void Profile() { }
    }

    [Authorize]
    private sealed class PrivateController
    {
        public void Index() { }
    }

    private sealed class SampleSessions : IUserSessionService
    {
        public int? GetUserId(string? id) => id == "valid" ? 1 : null;
        public string CreateSession(int userId) => throw new AssertFailedException();
        public void RemoveSession(string? sessionId) => throw new AssertFailedException();
    }

    [DataTestMethod]
    [DataRow(typeof(PublicController), "Index", null, true)]
    [DataRow(typeof(PublicController), "Profile", null, false)]
    [DataRow(typeof(PublicController), "Profile", "unknown", false)]
    [DataRow(typeof(PublicController), "Profile", "valid", true)]
    [DataRow(typeof(PrivateController), "Index", null, false)]
    [DataRow(typeof(PrivateController), "Index", "valid", true)]
    public void IsAuthorized_ChecksActionAndController(Type type, string action, string? id, bool expected)
    {
        var method = type.GetMethod(action)!;

        var allowed = AccessPolicy.IsAuthorized(method, id, new SampleSessions());

        Assert.AreEqual(expected, allowed);
    }
}
