using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHttpServer.Data;
using MiniHttpServer.Models;
using MiniHttpServer.ORM;

namespace IntegrationTests;

[TestClass]
public sealed class CrudTests
{
    private static readonly string Provider =
        Environment.GetEnvironmentVariable("ORIS_TEST_PROVIDER")?.ToLowerInvariant() ?? "sqlite";

    private static Database TestDatabase()
    {
        var connection = Environment.GetEnvironmentVariable("ORIS_TEST_CONNECTION") ?? Provider switch
        {
            "sqlite" => $"Data Source={Guid.NewGuid():N};Mode=Memory;Cache=Shared;Pooling=False",
            "sqlserver" => @"Server=(localdb)\MSSQLLocalDB;Database=tempdb;Integrated Security=True;TrustServerCertificate=True",
            _ => throw new InvalidOperationException("Укажите ORIS_TEST_CONNECTION для тестового сервера.")
        };
        return new Database(Provider, connection);
    }

    private static string Identity => Provider switch
    {
        "sqlite" => "INTEGER PRIMARY KEY",
        "postgresql" => "INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY",
        "sqlserver" => "INT IDENTITY PRIMARY KEY",
        _ => throw new InvalidOperationException("Неизвестный драйвер.")
    };

    private static string TextType => Provider == "sqlserver" ? "NVARCHAR(255)" : "VARCHAR(255)";

    [TestMethod]
    public async Task User_RoundTrip_PreservesUnicodeAndQuotes()
    {
        var initial = new User { Name = "Аня", Email = "anya@example.com", Age = 20 };
        var changed = new User { Id = 501, Name = "O'Neil", Email = "oneil@example.com", Age = 21 };
        var schema = $"\"Id\" {Identity}, \"Name\" {TextType}, \"Email\" {TextType}, \"Age\" INT";

        await WithTable(schema, async (db, table) =>
        {
            var orm = db.CreateContext();
            Assert.AreEqual(0, (await orm.GetAllAsync<User>(table)).Count);
            Assert.AreEqual(1, await orm.InsertAsync(table, initial));
            var user = (await orm.GetAllAsync<User>(table)).Single();
            Assert.AreEqual("Аня", user.Name);

            Assert.AreEqual(1, await orm.UpdateAsync(table, user.Id, changed));
            var after = await orm.GetByIdAsync<User>(table, user.Id);
            Assert.IsNotNull(after);
            Assert.AreEqual(user.Id, after.Id);
            Assert.AreEqual(changed.Name, after.Name);
            Assert.AreEqual(changed.Email, after.Email);
            Assert.AreEqual(changed.Age, after.Age);

            Assert.AreEqual(1, await orm.DeleteAsync(table, user.Id));
            Assert.IsNull(await orm.GetByIdAsync<User>(table, user.Id));
            Assert.AreEqual(0, await orm.DeleteAsync(table, user.Id));
        });
    }

    [TestMethod]
    public async Task Product_RoundTrip_PreservesDecimal()
    {
        var schema = $"\"Id\" {Identity}, \"Name\" {TextType}, \"Price\" DECIMAL(12,2)";
        await WithTable(schema, async (db, table) =>
        {
            var orm = db.CreateContext();
            var product = new Product { Name = "Book", Price = 50.85m };
            Assert.AreEqual(1, await orm.InsertAsync(table, product));
            var saved = (await orm.GetAllAsync<Product>(table)).Single();
            Assert.AreEqual(product.Price, saved.Price);

            product.Price = 70.99m;
            Assert.AreEqual(1, await orm.UpdateAsync(table, saved.Id, product));
            var updated = await orm.GetByIdAsync<Product>(table, saved.Id);
            Assert.AreEqual(product.Price, updated?.Price);
            Assert.AreEqual(product.Name, updated?.Name);
            Assert.AreEqual(1, await orm.DeleteAsync(table, saved.Id));
            Assert.AreEqual(0, (await orm.GetAllAsync<Product>(table)).Count);
        });
    }

    private sealed class Entry
    {
        public string Code { get; set; } = "";
        public int? Quantity { get; set; }
        public string? Note { get; set; }
    }

    [TestMethod]
    public async Task CustomKey_ApplicationAssignsKeyAndWritesNull()
    {
        var schema = $"\"Code\" {TextType} PRIMARY KEY, \"Quantity\" INT NULL, \"Note\" {TextType} NULL";
        await WithTable(schema, async (db, table) =>
        {
            var orm = db.CreateContext("Code", generatedKey: false);
            var row = new Entry { Code = "A'B", Quantity = 10 };
            Assert.AreEqual(1, await orm.InsertAsync(table, row));
            var saved = await orm.GetByIdAsync<Entry>(table, row.Code);
            Assert.IsNotNull(saved);
            Assert.IsNull(saved.Note);
            Assert.AreEqual(10, saved.Quantity);

            var changed = new Entry { Code = "other", Note = "Текст" };
            Assert.AreEqual(1, await orm.UpdateAsync(table, row.Code, changed));
            var updated = (await orm.GetAllAsync<Entry>(table)).Single();
            Assert.AreEqual(row.Code, updated.Code);
            Assert.IsNull(updated.Quantity);
            Assert.AreEqual("Текст", updated.Note);
            Assert.AreEqual(1, await orm.DeleteAsync(table, row.Code));
        });
    }

    [TestMethod]
    public async Task ConnectionDelegate_UsesSuppliedProvider()
    {
        await WithTable($"\"Id\" {Identity}, \"Name\" {TextType}", async (db, table) =>
        {
            var orm = new OrmContext(db.CreateConnection);
            Assert.AreEqual(1, await orm.InsertAsync(table, new { Name = "Alex" }));
            Assert.AreEqual("Alex", (await orm.GetAllAsync<User>(table)).Single().Name);
        });
    }

    private static async Task WithTable(string columns, Func<Database, string, Task> test)
    {
        var database = TestDatabase();
        string table = "OrisTest_" + Guid.NewGuid().ToString("N");
        // Первое соединение удерживает общую базу SQLite в памяти до окончания теста.
        await using var connection = database.CreateConnection();
        await connection.OpenAsync();
        await using var create = connection.CreateCommand();
        create.CommandText = $"CREATE TABLE \"{table}\" ({columns})";
        await create.ExecuteNonQueryAsync();

        try
        {
            await test(database, table);
        }
        finally
        {
            await using var cleanup = connection.CreateCommand();
            cleanup.CommandText = $"DROP TABLE \"{table}\"";
            await cleanup.ExecuteNonQueryAsync();
        }
    }
}
