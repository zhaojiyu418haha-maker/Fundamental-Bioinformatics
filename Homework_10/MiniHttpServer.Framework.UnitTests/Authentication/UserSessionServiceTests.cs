using MiniHttpServer.Framework.Authentication;
using MiniHttpServer.Services.Authentication;

namespace MiniHttpServer.Framework.UnitTests.Authentication;

[TestClass]
public sealed class UserSessionServiceTests
{
    [TestMethod]
    public void CreateSession_ReturnsNonEmptyId()
    {
        var service = new UserSessionService();

        string id = service.CreateSession(1);

        Assert.IsFalse(string.IsNullOrWhiteSpace(id));
    }

    [TestMethod]
    public void GetUserId_ActiveSession_ReturnsUserId()
    {
        var service = new UserSessionService();
        string id = service.CreateSession(42);

        int? userId = service.GetUserId(id);

        Assert.AreEqual(42, userId);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("   ")]
    public void GetUserId_MissingId_ReturnsNull(string? id)
    {
        var service = new UserSessionService();

        Assert.IsNull(service.GetUserId(id));
    }

    [TestMethod]
    public void GetUserId_UnknownId_ReturnsNull()
    {
        var service = new UserSessionService();

        Assert.IsNull(service.GetUserId("does-not-exist"));
    }

    [TestMethod]
    public void GetUserId_ExpiredSession_ReturnsNull()
    {
        // 寿命为 0 → 创建即过期
        var service = new UserSessionService(TimeSpan.Zero);
        string id = service.CreateSession(7);

        Assert.IsNull(service.GetUserId(id));
    }

    [TestMethod]
    public void RemoveSession_InvalidatesSession()
    {
        var service = new UserSessionService();
        string id = service.CreateSession(5);

        service.RemoveSession(id);

        Assert.IsNull(service.GetUserId(id));
    }

    [TestMethod]
    public void RemoveSession_UnknownId_DoesNotThrow()
    {
        var service = new UserSessionService();

        service.RemoveSession("nope");
        service.RemoveSession(null);
    }

    [TestMethod]
    public void CreateSession_ProducesUniqueIds()
    {
        var service = new UserSessionService();
        var ids = new HashSet<string>();

        for (int i = 0; i < 100; i++)
        {
            Assert.IsTrue(ids.Add(service.CreateSession(i)), $"第 {i} 个会话 ID 重复了");
        }

        Assert.AreEqual(100, ids.Count);
    }
}