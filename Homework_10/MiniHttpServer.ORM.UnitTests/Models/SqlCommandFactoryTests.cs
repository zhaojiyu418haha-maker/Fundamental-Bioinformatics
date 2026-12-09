using MiniHttpServer.ORM.UnitTests.Models;

namespace MiniHttpServer.ORM.UnitTests;

[TestClass]
public class SqlCommandFactoryTests
{
    private static User SampleUser() => new()
    {
        Id = 99,
        Name = "Alex",
        Email = "alex@example.com",
        Age = 20
    };

    // ---------- INSERT ----------

    [TestMethod]
    public void BuildInsert_ProducesParameterizedInsert()
    {
        SqlCommandDefinition definition =
            SqlCommandFactory.BuildInsert("users", SampleUser());

        StringAssert.StartsWith(definition.Sql, "INSERT INTO users (");
        StringAssert.Contains(definition.Sql, "Name");
        StringAssert.Contains(definition.Sql, "Email");
        StringAssert.Contains(definition.Sql, "Age");
        StringAssert.Contains(definition.Sql, "VALUES (@p0, @p1, @p2)");
    }

    [TestMethod]
    public void BuildInsert_ExcludesIdColumn()
    {
        SqlCommandDefinition definition =
            SqlCommandFactory.BuildInsert("users", SampleUser());

        int columnsEnd = definition.Sql.IndexOf("VALUES", StringComparison.Ordinal);
        string columns = definition.Sql[..columnsEnd];

        Assert.IsFalse(columns.Contains("Id"),
            "Id 由数据库生成，不应该出现在列清单里。");
    }

    [TestMethod]
    public void BuildInsert_PassesValuesAsParameters()
    {
        SqlCommandDefinition definition =
            SqlCommandFactory.BuildInsert("users", SampleUser());

        Assert.AreEqual(3, definition.Parameters.Count);
        Assert.AreEqual("Alex", definition.Parameters[0].Value);
        Assert.AreEqual("alex@example.com", definition.Parameters[1].Value);
        Assert.AreEqual(20, definition.Parameters[2].Value);

        Assert.IsFalse(definition.Parameters.Any(p => Equals(p.Value, 99)),
            "主键值不应该作为参数传给数据库。");
    }

    [TestMethod]
    public void BuildInsert_ThrowsForNullEntity()
    {
        Assert.ThrowsException<ArgumentNullException>(
            () => SqlCommandFactory.BuildInsert("users", null!));
    }

    [TestMethod]
    public void BuildInsert_ThrowsWhenNoWritableProperties()
    {
        Assert.ThrowsException<InvalidOperationException>(
            () => SqlCommandFactory.BuildInsert("users", new OnlyId { Id = 1 }));
    }

    // ---------- UPDATE ----------

    [TestMethod]
    public void BuildUpdate_SetsColumnsAndFiltersById()
    {
        SqlCommandDefinition definition =
            SqlCommandFactory.BuildUpdate("users", 5, SampleUser());

        StringAssert.StartsWith(definition.Sql, "UPDATE users SET ");
        StringAssert.EndsWith(definition.Sql, "WHERE Id = @id");
    }

    [TestMethod]
    public void BuildUpdate_DoesNotModifyPrimaryKey()
    {
        SqlCommandDefinition definition =
            SqlCommandFactory.BuildUpdate("users", 5, SampleUser());

        string setClause = definition.Sql
            .Split("WHERE", StringSplitOptions.TrimEntries)[0];

        Assert.IsFalse(setClause.Contains("Id = "),
            "SET 里不能出现 Id，否则会修改主键。");

        Assert.AreEqual("@id", definition.Parameters[^1].Name);
        Assert.AreEqual(5, definition.Parameters[^1].Value);

        Assert.IsFalse(definition.Parameters.Any(p => Equals(p.Value, 99)));
    }

    // ---------- DELETE ----------

    [TestMethod]
    public void BuildDelete_UsesParameterizedId()
    {
        SqlCommandDefinition definition =
            SqlCommandFactory.BuildDelete("users", 7);

        Assert.AreEqual("DELETE FROM users WHERE Id = @id", definition.Sql);
        Assert.AreEqual(1, definition.Parameters.Count);
        Assert.AreEqual("@id", definition.Parameters[0].Name);
        Assert.AreEqual(7, definition.Parameters[0].Value);
    }

    // ---------- SELECT ----------

    [TestMethod]
    public void BuildSelectAll_UsesValidatedTableName()
    {
        SqlCommandDefinition definition =
            SqlCommandFactory.BuildSelectAll("products");

        Assert.AreEqual("SELECT * FROM products", definition.Sql);
        Assert.AreEqual(0, definition.Parameters.Count);
    }

    [TestMethod]
    public void BuildSelectById_FiltersById()
    {
        SqlCommandDefinition definition =
            SqlCommandFactory.BuildSelectById("users", 3);

        Assert.AreEqual("SELECT * FROM users WHERE Id = @id", definition.Sql);
        Assert.AreEqual(3, definition.Parameters[0].Value);
    }

    // ---------- 多模型 + 非法表名 ----------

    [TestMethod]
    public void BuildInsert_WorksForDifferentModels()
    {
        var product = new Product { Name = "Keyboard", Price = 4999.90m };

        SqlCommandDefinition definition =
            SqlCommandFactory.BuildInsert("products", product);

        StringAssert.Contains(definition.Sql, "INSERT INTO products (Name, Price)");
        Assert.AreEqual(2, definition.Parameters.Count);
        Assert.AreEqual(4999.90m, definition.Parameters[1].Value);
    }

    [TestMethod]
    public void BuildDelete_RejectsInvalidTableName()
    {
        Assert.ThrowsException<ArgumentException>(
            () => SqlCommandFactory.BuildDelete("users; DROP TABLE users", 1));
    }
}