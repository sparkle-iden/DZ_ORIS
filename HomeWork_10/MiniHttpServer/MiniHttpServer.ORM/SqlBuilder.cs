using System.Data;
using System.Reflection;
using System.Text.RegularExpressions;

namespace MiniHttpServer.ORM;

public sealed class SqlBuilder
{
    private readonly SqlDialect dialect;
    private readonly string keyColumn;
    private readonly bool generatedKey;

    public SqlBuilder(SqlDialect? dialect = null, string keyColumn = "Id", bool generatedKey = true)
    {
        this.dialect = dialect ?? new SqlDialect();
        Validate(keyColumn);
        this.keyColumn = keyColumn;
        this.generatedKey = generatedKey;
    }

    private static void Validate(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || !Regex.IsMatch(name, @"\A[A-Za-z_][A-Za-z0-9_]*\z"))
            throw new ArgumentException("Недопустимый SQL-идентификатор.", nameof(name));
    }

    public string Identifier(string name)
    {
        Validate(name);
        return dialect.QuoteIdentifier(name);
    }

    private string Table(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return string.Join(".", name.Split('.').Select(Identifier));
    }

    public SqlStatement Select(string table) => new($"SELECT * FROM {Table(table)}", []);

    public SqlStatement SelectById(string table, object id) =>
        ByKey($"SELECT * FROM {Table(table)}", id, []);

    public SqlStatement Delete(string table, object id) =>
        ByKey($"DELETE FROM {Table(table)}", id, []);

    public SqlStatement Insert<T>(string table, T entity) where T : class =>
        Write(table, entity, null);

    public SqlStatement Update<T>(string table, object id, T entity) where T : class
    {
        ArgumentNullException.ThrowIfNull(id);
        return Write(table, entity, id);
    }

    private SqlStatement ByKey(string sql, object id, List<SqlArgument> arguments)
    {
        ArgumentNullException.ThrowIfNull(id);
        string marker = Add(arguments, id, id.GetType());
        return new SqlStatement($"{sql} WHERE {Identifier(keyColumn)} = {marker}", arguments);
    }

    private SqlStatement Write<T>(string table, T entity, object? id) where T : class
    {
        ArgumentNullException.ThrowIfNull(entity);
        string target = Table(table);
        var columns = new List<string>();
        var markers = new List<string>();
        var arguments = new List<SqlArgument>();
        foreach (var property in entity.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public))
        {
            if (property.GetMethod?.IsPublic != true || property.GetIndexParameters().Length != 0) continue;
            bool key = property.Name.Equals(keyColumn, StringComparison.OrdinalIgnoreCase);
            if (key && (generatedKey || id != null)) continue;

            columns.Add(Identifier(property.Name));
            markers.Add(Add(arguments, property.GetValue(entity), property.PropertyType));
        }
        if (columns.Count == 0)
            throw new ArgumentException("Нет столбцов для записи.", nameof(entity));

        if (id == null)
        {
            string sql = $"INSERT INTO {target} ({string.Join(", ", columns)}) VALUES ({string.Join(", ", markers)})";
            return new SqlStatement(sql, arguments);
        }

        // Для позиционных параметров ключ обязательно идёт последним.
        var assignments = columns.Zip(markers, (column, marker) => $"{column} = {marker}");
        return ByKey($"UPDATE {target} SET {string.Join(", ", assignments)}", id, arguments);
    }

    private string Add(List<SqlArgument> arguments, object? value, Type declared)
    {
        int index = arguments.Count;
        var type = Nullable.GetUnderlyingType(declared) ?? declared;
        if (type.IsEnum)
        {
            type = Enum.GetUnderlyingType(type);
            if (value != null) value = Convert.ChangeType(value, type);
        }
        // При NULL драйвер не может вывести тип из самого значения.
        DbType? dbType = value is null ? NullType(type) : null;
        arguments.Add(new SqlArgument(dialect.ParameterName(index), value ?? DBNull.Value, dbType));
        return dialect.Placeholder(index);
    }

    private static DbType? NullType(Type type)
    {
        if (type == typeof(Guid)) return DbType.Guid;
        if (type == typeof(byte[])) return DbType.Binary;
        if (type == typeof(DateTimeOffset)) return DbType.DateTimeOffset;
        if (type == typeof(TimeSpan)) return DbType.Time;
        return Type.GetTypeCode(type) switch
        {
            TypeCode.String => DbType.String,
            TypeCode.Boolean => DbType.Boolean,
            TypeCode.Byte => DbType.Byte,
            TypeCode.Int16 => DbType.Int16,
            TypeCode.Int32 => DbType.Int32,
            TypeCode.Int64 => DbType.Int64,
            TypeCode.Decimal => DbType.Decimal,
            TypeCode.Single => DbType.Single,
            TypeCode.Double => DbType.Double,
            TypeCode.DateTime => DbType.DateTime,
            _ => null
        };
    }
}
