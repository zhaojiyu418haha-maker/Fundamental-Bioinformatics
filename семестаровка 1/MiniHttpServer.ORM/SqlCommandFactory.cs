using System.Reflection;

namespace MiniHttpServer.ORM;

/// <summary>
/// 根据模型类型生成参数化的 INSERT / UPDATE / DELETE / SELECT。
/// 纯函数，不访问数据库，便于单元测试。
/// </summary>
public static class SqlCommandFactory
{
    /// <summary>主键列名（教学约定）。</summary>
    public const string PrimaryKey = "Id";

    public static SqlCommandDefinition BuildSelectAll(string tableName) =>
        new($"SELECT * FROM {SqlIdentifier.Validate(tableName)}",
            Array.Empty<SqlParameterValue>());

    public static SqlCommandDefinition BuildSelectById(string tableName, int id) =>
        new($"SELECT * FROM {SqlIdentifier.Validate(tableName)} " +
            $"WHERE {PrimaryKey} = @id",
            new[] { new SqlParameterValue("@id", id) });

    /// <summary>
    /// 生成 INSERT。Id 由数据库自动生成，所以不放进列清单。
    /// </summary>
    public static SqlCommandDefinition BuildInsert(string tableName, object entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        string table = SqlIdentifier.Validate(tableName);

        PropertyInfo[] properties = GetMappedProperties(entity.GetType(), includeId: false);

        if (properties.Length == 0)
        {
            throw new InvalidOperationException("模型中没有可写入的属性。");
        }

        string columns = string.Join(", ",
            properties.Select(property => SqlIdentifier.Validate(property.Name)));

        SqlParameterValue[] parameters = properties
            .Select((property, index) =>
                new SqlParameterValue($"@p{index}", property.GetValue(entity)))
            .ToArray();

        string parameterList = string.Join(", ", parameters.Select(p => p.Name));

        return new SqlCommandDefinition(
            $"INSERT INTO {table} ({columns}) VALUES ({parameterList})",
            parameters);
    }

    /// <summary>
    /// 生成 UPDATE。SET 里不含 Id，WHERE 用主键。
    /// </summary>
    public static SqlCommandDefinition BuildUpdate(
        string tableName, int id, object entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        string table = SqlIdentifier.Validate(tableName);

        PropertyInfo[] properties = GetMappedProperties(entity.GetType(), includeId: false);

        if (properties.Length == 0)
        {
            throw new InvalidOperationException("模型中没有可更新的属性。");
        }

        string setList = string.Join(", ",
            properties.Select((property, index) =>
                $"{SqlIdentifier.Validate(property.Name)} = @p{index}"));

        var parameters = properties
            .Select((property, index) =>
                new SqlParameterValue($"@p{index}", property.GetValue(entity)))
            .ToList();

        parameters.Add(new SqlParameterValue("@id", id));

        return new SqlCommandDefinition(
            $"UPDATE {table} SET {setList} WHERE {PrimaryKey} = @id",
            parameters);
    }

    public static SqlCommandDefinition BuildDelete(string tableName, int id) =>
        new($"DELETE FROM {SqlIdentifier.Validate(tableName)} " +
            $"WHERE {PrimaryKey} = @id",
            new[] { new SqlParameterValue("@id", id) });

    /// <summary>
    /// 取出参与映射的属性：公共实例、可读可写、不是索引器；
    /// includeId 为 false 时排除主键 Id。
    /// </summary>
    private static PropertyInfo[] GetMappedProperties(Type type, bool includeId) =>
        type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(property => property.CanRead
                            && property.CanWrite
                            && property.SetMethod?.IsPublic == true
                            && property.GetIndexParameters().Length == 0)
            .Where(property => includeId ||
                !string.Equals(property.Name, PrimaryKey, StringComparison.OrdinalIgnoreCase))
            .ToArray();
}