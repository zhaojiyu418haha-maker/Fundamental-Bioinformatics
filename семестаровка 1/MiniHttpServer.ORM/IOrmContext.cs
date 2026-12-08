namespace MiniHttpServer.ORM;

/// <summary>
/// 定义关系数据库基本 CRUD 操作的契约。
/// </summary>
public interface IOrmContext
{
    /// <summary>
    /// 按主键 Id 获取单条记录；不存在时返回 null。
    /// </summary>
    Task<T?> GetByIdAsync<T>(
        string tableName,
        int id,
        CancellationToken cancellationToken = default)
        where T : class, new();
    /// <summary>
    /// 异步获取指定表的所有记录；表为空时返回空集合。
    /// </summary>
    Task<IReadOnlyList<T>> GetAllAsync<T>(
        string tableName,
        CancellationToken cancellationToken = default)
        where T : class, new();

    Task<IReadOnlyList<T>> QueryAsync<T>(
    string sql,
    IReadOnlyDictionary<string, object?>? parameters = null,
    CancellationToken cancellationToken = default)
    where T : class, new();

    Task<int> ExecuteAsync(
    string sql,
    IReadOnlyDictionary<string, object?>? parameters = null,
    CancellationToken cancellationToken = default);

    /// <summary>
    /// 异步插入一条记录，返回受影响的行数。
    /// </summary>
    Task<int> InsertAsync<T>(
        string tableName,
        T entity,
        CancellationToken cancellationToken = default)
        where T : class;

    /// <summary>
    /// 按主键 Id 修改记录，返回受影响的行数。
    /// </summary>
    Task<int> UpdateAsync<T>(
        string tableName,
        int id,
        T entity,
        CancellationToken cancellationToken = default)
        where T : class;

    /// <summary>
    /// 按主键 Id 删除记录，返回受影响的行数。
    /// </summary>
    Task<int> DeleteAsync(
        string tableName,
        int id,
        CancellationToken cancellationToken = default);
}