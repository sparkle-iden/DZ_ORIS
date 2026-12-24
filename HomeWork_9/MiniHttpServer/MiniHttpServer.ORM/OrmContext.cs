using System.Data.Common;

namespace MiniHttpServer.ORM;

/// <summary>На каждую операцию открывает и освобождает собственное соединение.</summary>
public sealed class OrmContext : IOrmContext
{
    private readonly Func<DbConnection> createConnection;
    private readonly SqlBuilder sql;

    /// <summary>Использует фабрику драйвера ADO.NET, выбранную приложением.</summary>
    public OrmContext(DbProviderFactory provider, string connectionString,
        SqlDialect? dialect = null, string keyColumn = "Id", bool generatedKey = true)
        : this(() => Create(provider, connectionString), dialect, keyColumn, generatedKey)
    {
        ArgumentNullException.ThrowIfNull(provider);
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
    }

    /// <summary>Функция должна каждый раз возвращать новое закрытое соединение.</summary>
    public OrmContext(Func<DbConnection> createConnection,
        SqlDialect? dialect = null, string keyColumn = "Id", bool generatedKey = true)
    {
        ArgumentNullException.ThrowIfNull(createConnection);
        this.createConnection = createConnection;
        sql = new SqlBuilder(dialect, keyColumn, generatedKey);
    }

    private static DbConnection Create(DbProviderFactory provider, string connectionString)
    {
        var connection = provider.CreateConnection()
            ?? throw new InvalidOperationException("Провайдер не создал соединение.");
        try
        {
            connection.ConnectionString = connectionString;
            return connection;
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }

    public Task<IReadOnlyList<T>> GetAllAsync<T>(string tableName, CancellationToken cancellationToken = default)
        where T : class, new() =>
        QueryAsync<T>(sql.Select(tableName), cancellationToken);

    public async Task<T?> GetByIdAsync<T>(string tableName, object id, CancellationToken cancellationToken = default)
        where T : class, new()
    {
        var rows = await QueryAsync<T>(sql.SelectById(tableName, id), cancellationToken);
        return rows.SingleOrDefault();
    }

    public Task<int> InsertAsync<T>(string tableName, T entity, CancellationToken cancellationToken = default)
        where T : class =>
        ExecuteAsync(sql.Insert(tableName, entity), cancellationToken);

    public Task<int> UpdateAsync<T>(string tableName, object id, T entity, CancellationToken cancellationToken = default)
        where T : class =>
        ExecuteAsync(sql.Update(tableName, id, entity), cancellationToken);

    public Task<int> DeleteAsync(string tableName, object id, CancellationToken cancellationToken = default) =>
        ExecuteAsync(sql.Delete(tableName, id), cancellationToken);

    private async Task<IReadOnlyList<T>> QueryAsync<T>(SqlStatement statement, CancellationToken token)
        where T : class, new()
    {
        token.ThrowIfCancellationRequested();
        await using var connection = createConnection();
        await connection.OpenAsync(token);
        await using var command = connection.CreateCommand();
        statement.Bind(command);
        await using var reader = await command.ExecuteReaderAsync(token);
        var mapper = new RowMapper<T>(reader);
        var rows = new List<T>();
        while (await reader.ReadAsync(token)) rows.Add(mapper.Read(reader));
        return rows;
    }

    private async Task<int> ExecuteAsync(SqlStatement statement, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        await using var connection = createConnection();
        await connection.OpenAsync(token);
        await using var command = connection.CreateCommand();
        statement.Bind(command);
        return await command.ExecuteNonQueryAsync(token);
    }
}
