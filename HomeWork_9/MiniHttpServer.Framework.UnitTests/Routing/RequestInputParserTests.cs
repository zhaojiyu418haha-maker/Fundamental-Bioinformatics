using System.Collections.Specialized;
using MiniHttpServer.Framework.Routing;

namespace MiniHttpServer.Framework.UnitTests.Routing;

[TestClass]
public class RequestInputParserTests
{
    [TestMethod]
    public void ParseFormBody_TwoPairs_ReturnsBothValues()
    {
        // Arrange
        const string body = "name=Alex&age=20";

        // Act
        Dictionary<string, string> inputs = RequestInputParser.ParseFormBody(body);

        // Assert
        Assert.AreEqual("Alex", inputs["name"]);
        Assert.AreEqual("20", inputs["age"]);
        Assert.AreEqual(2, inputs.Count);
    }

    [TestMethod]
    public void ParseFormBody_PlusSign_DecodesAsSpace()
    {
        // Arrange
        const string body = "message=hello+world";

        // Act
        Dictionary<string, string> inputs = RequestInputParser.ParseFormBody(body);

        // Assert
        Assert.AreEqual("hello world", inputs["message"]);
    }

    [TestMethod]
    public void ParseFormBody_PercentEncoded_DecodesUtf8()
    {
        // Arrange
        const string body = "name=%D0%90%D0%BB%D0%B5%D0%BA%D1%81";

        // Act
        Dictionary<string, string> inputs = RequestInputParser.ParseFormBody(body);

        // Assert
        Assert.AreEqual("Алекс", inputs["name"]);
    }

    [TestMethod]
    public void ParseFormBody_EmptyBody_ReturnsEmptyDictionary()
    {
        // Arrange
        const string body = "";

        // Act
        Dictionary<string, string> inputs = RequestInputParser.ParseFormBody(body);

        // Assert
        Assert.AreEqual(0, inputs.Count);
    }

    [TestMethod]
    public void ParseFormBody_MissingValue_ReturnsEmptyString()
    {
        // Arrange
        const string body = "flag";

        // Act
        Dictionary<string, string> inputs = RequestInputParser.ParseFormBody(body);

        // Assert
        Assert.AreEqual("", inputs["flag"]);
    }

    [TestMethod]
    public void FromQuery_TwoKeys_ReturnsDictionary()
    {
        // Arrange
        var query = new NameValueCollection
        {
            { "id", "1" },
            { "name", "Alex" }
        };

        // Act
        Dictionary<string, string> inputs = RequestInputParser.FromQuery(query);

        // Assert
        Assert.AreEqual("1", inputs["id"]);
        Assert.AreEqual("Alex", inputs["name"]);
        Assert.AreEqual(2, inputs.Count);
    }

    [TestMethod]
    public void FromQuery_EmptyQuery_ReturnsEmptyDictionary()
    {
        // Arrange
        var query = new NameValueCollection();

        // Act
        Dictionary<string, string> inputs = RequestInputParser.FromQuery(query);

        // Assert
        Assert.AreEqual(0, inputs.Count);
    }
}