using System.Data.Common;
using System.Globalization;
using System.Reflection;

namespace MiniHttpServer.ORM;

/// <summary>
/// 把结果集的每一行映射成模型对象。
/// 接受 DbDataReader，因此可以脱离数据库测试。
/// </summary>
public static class EntityReader
{
    public static async Task<List<T>> ReadAllAsync<T>(
        DbDataReader reader,
        CancellationToken cancellationToken = default)
        where T : class, new()
    {
        var result = new List<T>();

        PropertyInfo[] properties = typeof(T)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(property => property.CanWrite &&
                               property.SetMethod?.IsPublic == true &&
                               property.GetIndexParameters().Length == 0)
            .ToArray();

        var columns = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        for (int index = 0; index < reader.FieldCount; index++)
        {
            columns[reader.GetName(index)] = index;
        }

        while (await reader.ReadAsync(cancellationToken))
        {
            T entity = new();

            foreach (PropertyInfo property in properties)
            {
                if (!columns.TryGetValue(property.Name, out int ordinal))
                {
                    continue;
                }

                if (await reader.IsDBNullAsync(ordinal, cancellationToken))
                {
                    if (!property.PropertyType.IsValueType ||
                        Nullable.GetUnderlyingType(property.PropertyType) != null)
                    {
                        property.SetValue(entity, null);
                    }

                    continue;
                }

                object value = reader.GetValue(ordinal);

                Type targetType =
                    Nullable.GetUnderlyingType(property.PropertyType)
                    ?? property.PropertyType;

                object converted = targetType.IsInstanceOfType(value)
                    ? value
                    : targetType.IsEnum
                        ? Enum.ToObject(targetType, value)
                        : Convert.ChangeType(value, targetType, CultureInfo.InvariantCulture);

                property.SetValue(entity, converted);
            }

            result.Add(entity);
        }

        return result;
    }
}