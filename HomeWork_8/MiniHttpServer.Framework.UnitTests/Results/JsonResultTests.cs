using System.Text;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Framework.UnitTests.Results;

[TestClass]
public class JsonResultTests
{
    [TestMethod]
    public void BuildBody_Object_ReturnsSerializedJson()
    {
        // Arrange
        var result = new JsonResult(new { Id = 1, Message = "Hi" });

        // Act
        string json = Encoding.UTF8.GetString(result.BuildBody());

        // Assert
        StringAssert.Contains(json, "\"Id\":1");
        StringAssert.Contains(json, "\"Message\":\"Hi\"");
    }

    [TestMethod]
    public void BuildBody_DefaultStatus_HasJsonContentType()
    {
        // Arrange
        var result = new JsonResult(new { Id = 1 });

        // Act & Assert
        Assert.AreEqual("application/json; charset=utf-8", result.ContentType);
        Assert.AreEqual(200, result.StatusCode);
    }

    [TestMethod]
    public void BuildBody_CustomStatus_KeepsStatusCode()
    {
        // Arrange
        var result = new JsonResult(new { Error = "not found" }, 404);

        // Act & Assert
        Assert.AreEqual(404, result.StatusCode);
    }
}