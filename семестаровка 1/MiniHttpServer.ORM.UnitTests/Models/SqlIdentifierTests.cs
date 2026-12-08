using MiniHttpServer.ORM;

namespace MiniHttpServer.ORM.UnitTests;

[TestClass]
public class SqlIdentifierTests
{
    [DataTestMethod]
    [DataRow("users")]
    [DataRow("Products")]
    [DataRow("_tmp")]
    [DataRow("a1_b2")]
    public void Validate_AcceptsValidNames(string name)
    {
        Assert.AreEqual(name, SqlIdentifier.Validate(name));
    }

    [DataTestMethod]
    [DataRow("")]
    [DataRow("   ")]
    [DataRow("1abc")]
    [DataRow("a b")]
    [DataRow("a;b")]
    [DataRow("users; DROP TABLE users; --")]
    [DataRow("a-b")]
    [DataRow("таблица")]
    public void Validate_RejectsInvalidNames(string name)
    {
        Assert.ThrowsException<ArgumentException>(
            () => SqlIdentifier.Validate(name));
    }

    [TestMethod]
    public void Validate_RejectsNull()
    {
        Assert.ThrowsException<ArgumentException>(
            () => SqlIdentifier.Validate(null!));
    }
}