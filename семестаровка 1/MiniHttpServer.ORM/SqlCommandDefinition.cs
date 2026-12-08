namespace MiniHttpServer.ORM;

/// <summary>一个 SQL 参数的名字和值。</summary>
public sealed record SqlParameterValue(string Name, object? Value);

/// <summary>一条待执行的 SQL 及其参数。</summary>
public sealed record SqlCommandDefinition(
    string Sql,
    IReadOnlyList<SqlParameterValue> Parameters);