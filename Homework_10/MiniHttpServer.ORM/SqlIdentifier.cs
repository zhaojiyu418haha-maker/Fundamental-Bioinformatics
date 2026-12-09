using System.Text.RegularExpressions;

namespace MiniHttpServer.ORM;

/// <summary>
/// 校验 SQL 标识符（表名、列名）。校验通过后不加引号使用：
/// PostgreSQL 会把未加引号的标识符折叠成小写，正好对应建表时的写法。
/// </summary>
public static class SqlIdentifier
{
    private static readonly Regex Pattern =
        new(@"^[A-Za-z_][A-Za-z0-9_]*$", RegexOptions.Compiled);

    public static string Validate(string identifier)
    {
        if (string.IsNullOrWhiteSpace(identifier) ||
            !Pattern.IsMatch(identifier))
        {
            throw new ArgumentException(
                "无效的 SQL 标识符名称。",
                nameof(identifier));
        }

        return identifier;
    }
}