namespace MiniHttpServer.ORM;

/// <summary>Операции с моделями, свойства которых соответствуют столбцам таблицы.</summary>
public interface IOrmContext
{
    Task<IReadOnlyList<T>> GetAllAsync<T>(string tableName, CancellationToken cancellationToken = default)
        where T : class, new();

    Task<T?> GetByIdAsync<T>(string tableName, object id, CancellationToken cancellationToken = default)
        where T : class, new();

    Task<int> InsertAsync<T>(string tableName, T entity, CancellationToken cancellationToken = default)
        where T : class;

    Task<int> UpdateAsync<T>(string tableName, object id, T entity, CancellationToken cancellationToken = default)
        where T : class;

    Task<int> DeleteAsync(string tableName, object id, CancellationToken cancellationToken = default);
}
