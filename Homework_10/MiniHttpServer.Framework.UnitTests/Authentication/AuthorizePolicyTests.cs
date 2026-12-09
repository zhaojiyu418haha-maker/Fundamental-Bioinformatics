using System.Reflection;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Authentication;
using MiniHttpServer.Framework.Controllers;
using MiniHttpServer.Services.Authentication;

namespace MiniHttpServer.Framework.UnitTests.Authentication;

[TestClass]
public sealed class AuthorizePolicyTests
{
    private sealed class OpenController : BaseController
    {
        public void Open() { }
    }

    private sealed class LockedController : BaseController
    {
        [Authorize]
        public void Locked() { }
    }

    [Authorize]
    private sealed class LockedByClassController : BaseController
    {
        public void Any() { }
    }

    private static MethodInfo Method(Type type, string name) =>
        type.GetMethod(name)!;

    [TestMethod]
    public void Allows_NoAttribute_ReturnsTrue()
    {
        var sessions = new UserSessionService();

        bool allowed = AuthorizePolicy.Allows(
            typeof(OpenController),
            Method(typeof(OpenController), nameof(OpenController.Open)),
            sessions,
            sessionId: null);

        Assert.IsTrue(allowed);
    }

    [TestMethod]
    public void Allows_AttributeWithoutSession_ReturnsFalse()
    {
        var sessions = new UserSessionService();

        bool allowed = AuthorizePolicy.Allows(
            typeof(LockedController),
            Method(typeof(LockedController), nameof(LockedController.Locked)),
            sessions,
            sessionId: null);

        Assert.IsFalse(allowed);
    }

    [TestMethod]
    public void Allows_AttributeWithValidSession_ReturnsTrue()
    {
        var sessions = new UserSessionService();
        string sessionId = sessions.CreateSession(1);

        bool allowed = AuthorizePolicy.Allows(
            typeof(LockedController),
            Method(typeof(LockedController), nameof(LockedController.Locked)),
            sessions,
            sessionId);

        Assert.IsTrue(allowed);
    }

    [TestMethod]
    public void Allows_AttributeWithUnknownSession_ReturnsFalse()
    {
        var sessions = new UserSessionService();

        bool allowed = AuthorizePolicy.Allows(
            typeof(LockedController),
            Method(typeof(LockedController), nameof(LockedController.Locked)),
            sessions,
            sessionId: "forged-id");

        Assert.IsFalse(allowed);
    }

    [TestMethod]
    public void Allows_AttributeWithExpiredSession_ReturnsFalse()
    {
        var sessions = new UserSessionService(TimeSpan.Zero);
        string sessionId = sessions.CreateSession(1);

        bool allowed = AuthorizePolicy.Allows(
            typeof(LockedController),
            Method(typeof(LockedController), nameof(LockedController.Locked)),
            sessions,
            sessionId);

        Assert.IsFalse(allowed);
    }

    [TestMethod]
    public void Allows_ClassLevelAttribute_ReturnsFalseWithoutSession()
    {
        var sessions = new UserSessionService();

        bool allowed = AuthorizePolicy.Allows(
            typeof(LockedByClassController),
            Method(typeof(LockedByClassController), nameof(LockedByClassController.Any)),
            sessions,
            sessionId: null);

        Assert.IsFalse(allowed);
    }
}