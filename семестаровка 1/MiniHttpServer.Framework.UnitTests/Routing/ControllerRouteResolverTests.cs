using System.Reflection;
using MiniHttpServer.Framework.Attributes;
using MiniHttpServer.Framework.Routing;

namespace MiniHttpServer.Framework.UnitTests.Routing;

[TestClass]
public class ControllerRouteResolverTests
{
    [Controller]
    private sealed class SampleController
    {
        [Get] public void Index() { }

        [Post] public void Submit() { }

        public void NoAttribute() { }
    }

    [Controller]
    private abstract class AbstractController
    {
        [Get] public void Index() { }
    }

    private sealed class PlainClass
    {
        [Get] public void Index() { }
    }

    private static readonly Type[] Candidates =
    {
        typeof(SampleController),
        typeof(AbstractController),
        typeof(PlainClass)
    };

    [TestMethod]
    public void FindControllers_ExistingName_ReturnsController()
    {
        // Act
        Type? controller = ControllerRouteResolver.FindControllers(Candidates, "Sample").SingleOrDefault();

        // Assert
        Assert.AreEqual(typeof(SampleController), controller);
    }

    [TestMethod]
    public void FindControllers_LowerCaseName_MatchesIgnoringCase()
    {
        // Act
        Type? controller = ControllerRouteResolver.FindControllers(Candidates, "sample").SingleOrDefault();

        // Assert
        Assert.AreEqual(typeof(SampleController), controller);
    }

    [TestMethod]
    public void FindControllers_NameWithSuffix_ReturnsEmpty()
    {
        // Act
        IEnumerable<Type> controllers = ControllerRouteResolver.FindControllers(Candidates, "SampleController");

        // Assert
        Assert.AreEqual(0, controllers.Count());
    }

    [TestMethod]
    public void FindControllers_ClassWithoutAttribute_ReturnsEmpty()
    {
        // Act
        IEnumerable<Type> controllers = ControllerRouteResolver.FindControllers(Candidates, "PlainClass");

        // Assert
        Assert.AreEqual(0, controllers.Count());
    }

    [TestMethod]
    public void FindControllers_AbstractClass_ReturnsEmpty()
    {
        // Act
        IEnumerable<Type> controllers = ControllerRouteResolver.FindControllers(Candidates, "Abstract");

        // Assert
        Assert.AreEqual(0, controllers.Count());
    }

    [TestMethod]
    public void FindControllers_UnknownName_ReturnsEmpty()
    {
        // Act
        IEnumerable<Type> controllers = ControllerRouteResolver.FindControllers(Candidates, "Missing");

        // Assert
        Assert.AreEqual(0, controllers.Count());
    }

    [TestMethod]
    public void FindActions_GetAttribute_ReturnsMethod()
    {
        // Act
        MethodInfo? action = ControllerRouteResolver
            .FindActions(typeof(SampleController), "Index", "GET")
            .SingleOrDefault();

        // Assert
        Assert.IsNotNull(action);
        Assert.AreEqual("Index", action.Name);
    }

    [TestMethod]
    public void FindActions_PostActionRequestedWithGet_ReturnsEmpty()
    {
        // Act
        IEnumerable<MethodInfo> actions = ControllerRouteResolver
            .FindActions(typeof(SampleController), "Submit", "GET");

        // Assert
        Assert.AreEqual(0, actions.Count());
    }

    [TestMethod]
    public void FindActions_GetActionRequestedWithPost_ReturnsEmpty()
    {
        // Act
        IEnumerable<MethodInfo> actions = ControllerRouteResolver
            .FindActions(typeof(SampleController), "Index", "POST");

        // Assert
        Assert.AreEqual(0, actions.Count());
    }

    [TestMethod]
    public void FindActions_MethodWithoutAttribute_ReturnsEmpty()
    {
        // Act
        IEnumerable<MethodInfo> actions = ControllerRouteResolver
            .FindActions(typeof(SampleController), "NoAttribute", "GET");

        // Assert
        Assert.AreEqual(0, actions.Count());
    }

    [TestMethod]
    public void FindActions_UnknownAction_ReturnsEmpty()
    {
        // Act
        IEnumerable<MethodInfo> actions = ControllerRouteResolver
            .FindActions(typeof(SampleController), "Missing", "GET");

        // Assert
        Assert.AreEqual(0, actions.Count());
    }
}