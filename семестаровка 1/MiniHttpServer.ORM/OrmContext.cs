using System.Data.Common;
using Npgsql;

namespace MiniHttpServer.ORM;

public sealed class OrmContext : IOrmContext
{
    private readonly string _connectionString;

    public OrmContext(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _connectionString = connectionString;
    }

    public async Task<IReadOnlyList<T>> GetAllAsync<T>(
        string tableName,
        CancellationToken cancellationToken = default)
        where T : class, new()
    {
        SqlCommandDefinition definition =
            SqlCommandFactory.BuildSelectAll(tableName);

        await using NpgsqlConnection connection = await OpenAsync(cancellationToken);
        await using NpgsqlCommand command = CreateCommand(definition, connection);
        await using DbDataReader reader =
            await command.ExecuteReaderAsync(cancellationToken);

        return await EntityReader.ReadAllAsync<T>(reader, cancellationToken);
    }

    public async Task<IReadOnlyList<T>> QueryAsync<T>(
    string sql,
    IReadOnlyDictionary<string, object?>? parameters = null,
    CancellationToken cancellationToken = default)
    where T : class, new()
    {
        await using NpgsqlConnection connection =
            await OpenAsync(cancellationToken);

        await using NpgsqlCommand command =
            new(sql, connection);

        if (parameters is not null)
        {
            foreach (var parameter in parameters)
            {
                command.Parameters.AddWithValue(
                    parameter.Key,
                    parameter.Value ?? DBNull.Value);
            }
        }

        await using DbDataReader reader =
            await command.ExecuteReaderAsync(cancellationToken);

        return await EntityReader.ReadAllAsync<T>(
            reader,
            cancellationToken);
    }


    public async Task<int> ExecuteAsync(
    string sql,
    IReadOnlyDictionary<string, object?>? parameters = null,
    CancellationToken cancellationToken = default)
    {
        await using NpgsqlConnection connection =
            await OpenAsync(cancellationToken);

        await using NpgsqlCommand command =
            new(sql, connection);

        if (parameters is not null)
        {
            foreach (var parameter in parameters)
            {
                command.Parameters.AddWithValue(
                    parameter.Key,
                    parameter.Value ?? DBNull.Value);
            }
        }

        return await command.ExecuteNonQueryAsync(cancellationToken);
    }
    public async Task<T?> GetByIdAsync<T>(
        string tableName,
        int id,
        CancellationToken cancellationToken = default)
        where T : class, new()
    {
        SqlCommandDefinition definition =
            SqlCommandFactory.BuildSelectById(tableName, id);

        await using NpgsqlConnection connection = await OpenAsync(cancellationToken);
        await using NpgsqlCommand command = CreateCommand(definition, connection);
        await using DbDataReader reader =
            await command.ExecuteReaderAsync(cancellationToken);

        List<T> rows = await EntityReader.ReadAllAsync<T>(reader, cancellationToken);

        return rows.Count == 0 ? null : rows[0];
    }

    public async Task<int> InsertAsync<T>(
        string tableName,
        T entity,
        CancellationToken cancellationToken = default)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(entity);

        SqlCommandDefinition definition =
            SqlCommandFactory.BuildInsert(tableName, entity);

        await using NpgsqlConnection connection = await OpenAsync(cancellationToken);
        await using NpgsqlCommand command = CreateCommand(definition, connection);

        return await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<int> UpdateAsync<T>(
        string tableName,
        int id,
        T entity,
        CancellationToken cancellationToken = default)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(entity);

        SqlCommandDefinition definition =
            SqlCommandFactory.BuildUpdate(tableName, id, entity);

        await using NpgsqlConnection connection = await OpenAsync(cancellationToken);
        await using NpgsqlCommand command = CreateCommand(definition, connection);

        return await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<int> DeleteAsync(
        string tableName,
        int id,
        CancellationToken cancellationToken = default)
    {
        SqlCommandDefinition definition =
            SqlCommandFactory.BuildDelete(tableName, id);

        await using NpgsqlConnection connection = await OpenAsync(cancellationToken);
        await using NpgsqlCommand command = CreateCommand(definition, connection);

        return await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private async Task<NpgsqlConnection> OpenAsync(CancellationToken cancellationToken)
    {
        var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }

    /// <summary>按定义创建命令，参数值与 SQL 文本分开传递。</summary>
    private static NpgsqlCommand CreateCommand(
        SqlCommandDefinition definition,
        NpgsqlConnection connection)
    {
        var command = new NpgsqlCommand(definition.Sql, connection);

        foreach (SqlParameterValue parameter in definition.Parameters)
        {
            command.Parameters.AddWithValue(
                parameter.Name,
                parameter.Value ?? DBNull.Value);
        }

        return command;
    }
}