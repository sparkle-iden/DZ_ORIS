using System.Data.Common;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;
using MiniHttpServer.Framework.Configuration;
using MiniHttpServer.ORM;
using Npgsql;

namespace MiniHttpServer.Data;

/// <summary>Выбор драйвера и учебной базы выполняется на стороне приложения.</summary>
public sealed class Database
{
    private readonly DbProviderFactory factory;
    private readonly string connectionString;
    private readonly SqlDialect dialect;
    private readonly bool demo;

    private sealed class BracketDialect : SqlDialect
    {
        public override string QuoteIdentifier(string name) => $"[{name}]";
    }

    public Database(string provider, string connectionString)
    {
        (factory, dialect) = provider.Trim().ToLowerInvariant() switch
        {
            "sqlite" => ((DbProviderFactory)SqliteFactory.Instance, new SqlDialect()),
            "postgresql" => (NpgsqlFactory.Instance, new SqlDialect()),
            "sqlserver" => (SqlClientFactory.Instance, new BracketDialect()),
            _ => throw new ArgumentException("Выберите SQLite, PostgreSQL или SqlServer.", nameof(provider))
        };
        demo = factory == SqliteFactory.Instance && string.IsNullOrWhiteSpace(connectionString);
        if (demo)
        {
            var path = Path.Combine(AppContext.BaseDirectory, "OrisDb.sqlite");
            connectionString = new SqliteConnectionStringBuilder { DataSource = path }.ToString();
        }
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        this.connectionString = connectionString;
    }

    public static Database FromSettings(ServerSettings settings) => new(
        Environment.GetEnvironmentVariable("ORIS_PROVIDER") ?? settings.DatabaseProvider,
        Environment.GetEnvironmentVariable("ORIS_CONNECTION_STRING") ?? settings.ConnectionString);

    public IOrmContext CreateContext(string keyColumn = "Id", bool generatedKey = true) =>
        new OrmContext(factory, connectionString, dialect, keyColumn, generatedKey);

    public DbConnection CreateConnection()
    {
        var connection = factory.CreateConnection() ?? throw new InvalidOperationException("Нет драйвера.");
        connection.ConnectionString = connectionString;
        return connection;
    }

    public async Task InitializeDemoAsync()
    {
        if (!demo) return;
        await using var connection = CreateConnection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "Setup.SQLite.sql"));
        await command.ExecuteNonQueryAsync();
    }
}
