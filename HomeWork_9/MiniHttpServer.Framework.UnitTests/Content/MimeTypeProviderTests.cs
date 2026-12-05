using MiniHttpServer.Framework.Content;

namespace MiniHttpServer.Framework.UnitTests.Content;

[TestClass]
public class MimeTypeProviderTests
{
    [TestMethod]
    public void Get_HtmlFile_ReturnsHtmlMimeType()
    {
        // Act
        string mime = MimeTypeProvider.Get("index.html");

        // Assert
        Assert.AreEqual("text/html; charset=utf-8", mime);
    }

    [TestMethod]
    public void Get_UpperCaseExtension_ReturnsMimeType()
    {
        // Act
        string mime = MimeTypeProvider.Get("STYLE.CSS");

        // Assert
        Assert.AreEqual("text/css; charset=utf-8", mime);
    }

    [TestMethod]
    public void Get_UnknownExtension_ReturnsOctetStream()
    {
        // Act
        string mime = MimeTypeProvider.Get("data.xyz");

        // Assert
        Assert.AreEqual("application/octet-stream", mime);
    }

    [TestMethod]
    public void Get_FileWithoutExtension_ReturnsOctetStream()
    {
        // Act
        string mime = MimeTypeProvider.Get("README");

        // Assert
        Assert.AreEqual("application/octet-stream", mime);
    }
}