using System.Data;
using System.Data.Common;
using MiniHttpServer.ORM.UnitTests.Models;

namespace MiniHttpServer.ORM.UnitTests;

[TestClass]
public class EntityReaderTests
{
    // ---------- 辅助：造一张和 Users 表结构一样的 DataTable ----------

    private static DataTable CreateUserTable(bool includeEmail = true, bool addExtra = false)
    {
        var table = new DataTable();

        table.Columns.Add("Id", typeof(int));
        table.Columns.Add("Name", typeof(string));

        if (includeEmail)
        {
            table.Columns.Add("Email", typeof(string));
        }

        table.Columns.Add("Age", typeof(int));

        if (addExtra)
        {
            table.Columns.Add("Unknown", typeof(string));
        }

        return table;
    }

    // ---------- 基本映射 ----------

    [TestMethod]
    public async Task ReadAllAsync_MapsColumnsToProperties()
    {
        DataTable table = CreateUserTable();
        table.Rows.Add(1, "Alex", "alex@example.com", 20);
        table.Rows.Add(2, "Maria", "maria@example.com", 21);

        await using DbDataReader reader = table.CreateDataReader();

        List<User> users = await EntityReader.ReadAllAsync<User>(reader);

        Assert.AreEqual(2, users.Count);
        Assert.AreEqual(1, users[0].Id);
        Assert.AreEqual("Alex", users[0].Name);
        Assert.AreEqual("alex@example.com", users[0].Email);
        Assert.AreEqual(20, users[0].Age);
        Assert.AreEqual("Maria", users[1].Name);
        Assert.AreEqual(21, users[1].Age);
    }

    // ---------- 列与属性不匹配 ----------

    [TestMethod]
    public async Task ReadAllAsync_IgnoresColumnsMissingFromModel()
    {
        DataTable table = CreateUserTable(addExtra: true);
        table.Rows.Add(1, "Alex", "alex@example.com", 20, "лишнее");

        await using DbDataReader reader = table.CreateDataReader();

        List<User> users = await EntityReader.ReadAllAsync<User>(reader);

        Assert.AreEqual(1, users.Count);
        Assert.AreEqual("Alex", users[0].Name);
    }

    [TestMethod]
    public async Task ReadAllAsync_LeavesDefaultWhenColumnMissing()
    {
        DataTable table = CreateUserTable(includeEmail: false);
        table.Rows.Add(1, "Alex", 20);

        await using DbDataReader reader = table.CreateDataReader();

        List<User> users = await EntityReader.ReadAllAsync<User>(reader);

        Assert.AreEqual(string.Empty, users[0].Email);
    }

    [TestMethod]
    public async Task ReadAllAsync_MatchesColumnNamesCaseInsensitively()
    {
        var table = new DataTable();
        table.Columns.Add("ID", typeof(int));
        table.Columns.Add("NAME", typeof(string));
        table.Columns.Add("EMAIL", typeof(string));
        table.Columns.Add("AGE", typeof(int));
        table.Rows.Add(5, "Ivan", "ivan@example.com", 19);

        await using DbDataReader reader = table.CreateDataReader();

        List<User> users = await EntityReader.ReadAllAsync<User>(reader);

        Assert.AreEqual(5, users[0].Id);
        Assert.AreEqual("Ivan", users[0].Name);
    }

    // ---------- 类型转换 ----------

    [TestMethod]
    public async Task ReadAllAsync_ConvertsSqlValuesToPropertyTypes()
    {
        var table = new DataTable();
        table.Columns.Add("Id", typeof(long));     // 数据库里是 bigint
        table.Columns.Add("Name", typeof(string));
        table.Columns.Add("Email", typeof(string));
        table.Columns.Add("Age", typeof(long));
        table.Rows.Add(10L, "Alex", "a@x", 20L);

        await using DbDataReader reader = table.CreateDataReader();

        List<User> users = await EntityReader.ReadAllAsync<User>(reader);

        Assert.AreEqual(10, users[0].Id);
        Assert.AreEqual(20, users[0].Age);
    }

    [TestMethod]
    public async Task ReadAllAsync_MapsDecimal()
    {
        var table = new DataTable();
        table.Columns.Add("Id", typeof(int));
        table.Columns.Add("Name", typeof(string));
        table.Columns.Add("Price", typeof(decimal));
        table.Rows.Add(1, "Keyboard", 4999.90m);

        await using DbDataReader reader = table.CreateDataReader();

        List<Product> products = await EntityReader.ReadAllAsync<Product>(reader);

        Assert.AreEqual(1, products.Count);
        Assert.AreEqual(4999.90m, products[0].Price);
    }

    // ---------- NULL 与空结果 ----------

    [TestMethod]
    public async Task ReadAllAsync_HandlesDbNull()
    {
        DataTable table = CreateUserTable();
        table.Rows.Add(1, DBNull.Value, DBNull.Value, DBNull.Value);

        await using DbDataReader reader = table.CreateDataReader();

        List<User> users = await EntityReader.ReadAllAsync<User>(reader);

        Assert.IsNull(users[0].Name);      // 引用类型 → null
        Assert.AreEqual(0, users[0].Age);  // 值类型 → 保持默认值
    }

    [TestMethod]
    public async Task ReadAllAsync_ReturnsEmptyListForEmptyResult()
    {
        DataTable table = CreateUserTable();

        await using DbDataReader reader = table.CreateDataReader();

        List<User> users = await EntityReader.ReadAllAsync<User>(reader);

        Assert.AreEqual(0, users.Count);
    }
}