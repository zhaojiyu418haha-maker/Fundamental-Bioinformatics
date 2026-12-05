using System.Globalization;
using System.Reflection;
using MiniHttpServer.Framework.Routing;

namespace MiniHttpServer.Framework.UnitTests.Routing;

[TestClass]
public class ParameterBinderTests
{
    private sealed class SampleController
    {
        public void Details(int id, string name) { }

        public void Ratio(double ratio) { }

        public void NoParameters() { }
    }

    private static ParameterInfo[] ParametersOf(string methodName) =>
        typeof(SampleController).GetMethod(methodName)!.GetParameters();

    [TestMethod]
    public void TryBind_StringAndIntParameters_ReturnsConvertedValues()
    {
        // Arrange
        var inputs = new Dictionary<string, string> { ["id"] = "1", ["name"] = "Alex" };

        // Act
        bool success = ParameterBinder.TryBind(
            inputs, ParametersOf(nameof(SampleController.Details)), out object?[] args, out string error);

        // Assert
        Assert.IsTrue(success, error);
        Assert.AreEqual(1, args[0]);
        Assert.AreEqual("Alex", args[1]);
    }

    [TestMethod]
    public void TryBind_MissingParameter_ReturnsFalseAndNamesIt()
    {
        // Arrange
        var inputs = new Dictionary<string, string> { ["id"] = "1" };

        // Act
        bool success = ParameterBinder.TryBind(
            inputs, ParametersOf(nameof(SampleController.Details)), out _, out string error);

        // Assert
        Assert.IsFalse(success);
        StringAssert.Contains(error, "name");
    }

    [TestMethod]
    public void TryBind_InvalidNumber_ReturnsFalseAndDescribesValue()
    {
        // Arrange
        var inputs = new Dictionary<string, string> { ["id"] = "abc", ["name"] = "Alex" };

        // Act
        bool success = ParameterBinder.TryBind(
            inputs, ParametersOf(nameof(SampleController.Details)), out _, out string error);

        // Assert
        Assert.IsFalse(success);
        StringAssert.Contains(error, "abc");
    }

    [TestMethod]
    public void TryBind_NoParameters_ReturnsEmptyArray()
    {
        // Arrange
        var inputs = new Dictionary<string, string>();

        // Act
        bool success = ParameterBinder.TryBind(
            inputs, ParametersOf(nameof(SampleController.NoParameters)), out object?[] args, out _);

        // Assert
        Assert.IsTrue(success);
        Assert.AreEqual(0, args.Length);
    }

    [TestMethod]
    public void TryBind_DecimalValue_ParsesUnderRussianCulture()
    {
        // Arrange
        CultureInfo previousCulture = Thread.CurrentThread.CurrentCulture;
        Thread.CurrentThread.CurrentCulture = new CultureInfo("ru-RU");

        try
        {
            var inputs = new Dictionary<string, string> { ["ratio"] = "3.14" };

            // Act
            bool success = ParameterBinder.TryBind(
                inputs, ParametersOf(nameof(SampleController.Ratio)), out object?[] args, out string error);

            // Assert
            Assert.IsTrue(success, error);
            Assert.AreEqual(3.14, (double)args[0]!, 0.0001);
        }
        finally
        {
            Thread.CurrentThread.CurrentCulture = previousCulture;
        }
    }
}