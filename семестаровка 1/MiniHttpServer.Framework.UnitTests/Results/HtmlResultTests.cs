using System.Text;
using MiniHttpServer.Framework.Results;

namespace MiniHttpServer.Framework.UnitTests.Results;

[TestClass]
public class HtmlResultTests
{
    [TestMethod]
    public void BuildBody_Html_ReturnsUtf8Bytes()
    {
        // Arrange
        var result = new HtmlResult("<h1>Привет</h1>");

        // Act
        byte[] body = result.BuildBody();

        // Assert
        Assert.AreEqual("<h1>Привет</h1>", Encoding.UTF8.GetString(body));
        Assert.AreEqual(Encoding.UTF8.GetByteCount("<h1>Привет</h1>"), body.Length);
    }

    [TestMethod]
    public void BuildBody_DefaultStatus_HasHtmlContentType()
    {
        // Arrange
        var result = new HtmlResult("<p>x</p>");

        // Act & Assert
        Assert.AreEqual("text/html; charset=utf-8", result.ContentType);
        Assert.AreEqual(200, result.StatusCode);
    }
}