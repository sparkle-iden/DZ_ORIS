using MiniHttpServer.Services.Authentication;

namespace MiniHttpServer.UnitTests.Services;

[TestClass]
public sealed class UserSessionServiceTests
{
    private sealed class Clock : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = DateTimeOffset.UnixEpoch;
        public override DateTimeOffset GetUtcNow() => Now;
    }

    [TestMethod]
    public void CreateSession_ValidUser_ResolvesUserId()
    {
        var sessions = new UserSessionService();

        var id = sessions.CreateSession(7);

        Assert.AreEqual(7, sessions.GetUserId(id));
    }

    [TestMethod]
    public void CreateSession_ParallelCalls_AssignsUniqueIds()
    {
        var sessions = new UserSessionService();

        var ids = Enumerable.Range(1, 100).AsParallel().Select(sessions.CreateSession).ToArray();

        Assert.AreEqual(100, ids.Distinct().Count());
    }

    [DataTestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("unknown")]
    public void GetUserId_InvalidSession_ReturnsNull(string? sessionId)
    {
        var sessions = new UserSessionService();

        var user = sessions.GetUserId(sessionId);

        Assert.IsNull(user);
    }

    [TestMethod]
    public void GetUserId_AtExpiry_RemovesSession()
    {
        var clock = new Clock();
        var sessions = new UserSessionService(clock);
        string id = sessions.CreateSession(1);

        clock.Now += TimeSpan.FromMinutes(30);

        Assert.IsNull(sessions.GetUserId(id));
        clock.Now = DateTimeOffset.UnixEpoch;
        Assert.IsNull(sessions.GetUserId(id));
    }

    [TestMethod]
    public void GetUserId_BeforeExpiry_StillValid()
    {
        var clock = new Clock();
        var sessions = new UserSessionService(clock);
        string id = sessions.CreateSession(2);

        clock.Now += TimeSpan.FromMinutes(29);

        Assert.AreEqual(2, sessions.GetUserId(id));
    }

    [TestMethod]
    public void RemoveSession_OneDevice_KeepsOtherSession()
    {
        var sessions = new UserSessionService();
        var first = sessions.CreateSession(3);
        var second = sessions.CreateSession(3);

        sessions.RemoveSession(first);

        Assert.IsNull(sessions.GetUserId(first));
        Assert.AreEqual(3, sessions.GetUserId(second));
    }
}
