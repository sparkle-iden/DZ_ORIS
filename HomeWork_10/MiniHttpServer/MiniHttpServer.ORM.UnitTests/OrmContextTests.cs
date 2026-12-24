using System.Data;
using System.Data.Common;

namespace MiniHttpServer.ORM.UnitTests;

[TestClass]
public sealed class OrmContextTests
{
    private static readonly SqlBuilder Sql = new();

    private sealed class User
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int? Age { get; set; }
    }

    private sealed class Product
    {
        public int Id { get; set; }
        public decimal Price { get; set; }
    }

    [DataTestMethod]
    [DataRow("Users")]
    [DataRow("Products2")]
    [DataRow("_Test_1")]
    public void Identifier_Valid_QuotesName(string table)
    {
        var result = Sql.Identifier(table);

        Assert.AreEqual($"\"{table}\"", result);
    }

    [DataTestMethod]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("users;")]
    [DataRow("abc]")]
    [DataRow("1users")]
    [DataRow("dbo.Users")]
    [DataRow("x\n")]
    public void Identifier_Invalid_Throws(string table)
    {
        Assert.ThrowsException<ArgumentException>(() => Sql.Identifier(table));
    }

    [TestMethod]
    public void Insert_User_ExcludesIdentityAndUsesParameters()
    {
        var row = new User { Id = 42, Name = "O'Neil", Age = null };

        var command = Sql.Insert("Users", row);

        Assert.AreEqual("INSERT INTO \"Users\" (\"Name\", \"Age\") VALUES (@p0, @p1)", command.Text);
        Assert.AreEqual(row.Name, command.Arguments[0].Value);
        Assert.AreEqual(DBNull.Value, command.Arguments[1].Value);
    }

    [TestMethod]
    public void Update_Product_FiltersByArgumentAndPreservesId()
    {
        var row = new Product { Id = 100, Price = 4.25m };

        var command = Sql.Update("Products", 7, row);

        Assert.AreEqual("UPDATE \"Products\" SET \"Price\" = @p0 WHERE \"Id\" = @p1", command.Text);
        Assert.AreEqual(7, command.Arguments[^1].Value);
        Assert.AreEqual(row.Price, command.Arguments[0].Value);
    }

    [TestMethod]
    public void Delete_Record_UsesIdParameter()
    {
        const int id = 6;

        var command = Sql.Delete("Users", id);

        Assert.AreEqual("DELETE FROM \"Users\" WHERE \"Id\" = @p0", command.Text);
        Assert.AreEqual(id, command.Arguments[^1].Value);
    }

    [TestMethod]
    public void Select_ById_UsesIdParameter()
    {
        const int id = 77;

        var command = Sql.SelectById("Products", id);

        Assert.AreEqual("SELECT * FROM \"Products\" WHERE \"Id\" = @p0", command.Text);
        Assert.AreEqual(id, command.Arguments[^1].Value);
    }

    [TestMethod]
    public void Insert_MissingEntity_RejectsNull()
    {
        Assert.ThrowsException<ArgumentNullException>(() => Sql.Insert<User>("Users", null!));
    }

    [TestMethod]
    public void Update_OnlyKey_RejectsEmptyAssignment()
    {
        var row = new { Id = 1 };

        Assert.ThrowsException<ArgumentException>(() => Sql.Update("Users", 1, row));
    }

    [TestMethod]
    public void Constructor_NoConnectionString_RejectsEmptyInput()
    {
        Assert.ThrowsException<ArgumentException>(() => new OrmContext(new StubFactory(), ""));
    }

    private sealed class StubFactory : DbProviderFactory { }

    private sealed class PositionalDialect : SqlDialect
    {
        public override string QuoteIdentifier(string name) => "`" + name + "`";
        public override string Placeholder(int index) => "?";
    }

    [TestMethod]
    public void Update_PositionalParameters_FollowsSqlOrder()
    {
        var builder = new SqlBuilder(new PositionalDialect(), "Code", generatedKey: false);
        var row = new { Code = "ignore", Title = "A", Price = 42m };

        var statement = builder.Update("shop.Items", "sku-2", row);

        Assert.AreEqual("UPDATE `shop`.`Items` SET `Title` = ?, `Price` = ? WHERE `Code` = ?", statement.Text);
        CollectionAssert.AreEqual(new object[] { "A", 42m, "sku-2" },
            statement.Arguments.Select(x => x.Value).ToArray());
    }

    [TestMethod]
    public void Insert_NonGeneratedKey_IncludesItInParameters()
    {
        var builder = new SqlBuilder(keyColumn: "Code", generatedKey: false);

        var command = builder.Insert("Items", new { Code = "A", Cost = 2m });

        Assert.AreEqual("INSERT INTO \"Items\" (\"Code\", \"Cost\") VALUES (@p0, @p1)", command.Text);
        Assert.AreEqual("A", command.Arguments[0].Value);
    }

    [TestMethod]
    public void Insert_NullValue_CarriesDeclaredType()
    {
        var command = Sql.Insert("Users", new User());

        Assert.AreEqual(DbType.String, command.Arguments[0].Type);
        Assert.AreEqual(DbType.Int32, command.Arguments[1].Type);
    }

    [DataTestMethod]
    [DataRow(".Users")]
    [DataRow("schema..Users")]
    [DataRow("shop.Users;")]
    public void Select_BadSchema_RejectsName(string name)
    {
        Assert.ThrowsException<ArgumentException>(() => Sql.Select(name));
    }

    [TestMethod]
    public void Update_NullId_RejectsMissingKey()
    {
        Assert.ThrowsException<ArgumentNullException>(() => Sql.Update("Users", null!, new User()));
    }

    [TestMethod]
    public async Task GetAllAsync_AlreadyCancelled_DoesNotOpenConnection()
    {
        var orm = new OrmContext(() => throw new AssertFailedException("Открыто подключение"));
        var token = new CancellationToken(canceled: true);

        await Assert.ThrowsExceptionAsync<OperationCanceledException>(() => orm.GetAllAsync<User>("Users", token));
    }

    [TestMethod]
    public void Read_ColumnNames_MapRegardlessOfOrderOrCase()
    {
        using var table = new DataTable();
        table.Columns.Add("NAME");
        table.Columns.Add("Ignored");
        table.Columns.Add("id", typeof(long));
        table.Columns.Add("Age", typeof(int));
        table.Rows.Add("Alex", "extra", 3L, DBNull.Value);
        using var reader = table.CreateDataReader();
        var mapper = new RowMapper<User>(reader);
        reader.Read();

        var user = mapper.Read(reader);

        Assert.AreEqual(3, user.Id);
        Assert.AreEqual("Alex", user.Name);
        Assert.IsNull(user.Age);
    }

    [TestMethod]
    public void Read_Decimal_ConvertsInvariantText()
    {
        using var table = new DataTable();
        table.Columns.Add("Price");
        table.Rows.Add("12.34");
        using var reader = table.CreateDataReader();
        var mapper = new RowMapper<Product>(reader);
        reader.Read();

        var product = mapper.Read(reader);

        Assert.AreEqual(12.34m, product.Price);
    }
}
