using System.Data;
using System.Globalization;
using System.Reflection;

namespace MiniHttpServer.ORM;

public sealed class RowMapper<T> where T : class, new()
{
    private readonly List<(PropertyInfo Property, int Index)> fields = [];

    public RowMapper(IDataRecord schema)
    {
        var names = Enumerable.Range(0, schema.FieldCount)
            .ToDictionary(schema.GetName, StringComparer.OrdinalIgnoreCase);
        foreach (var property in typeof(T).GetProperties(BindingFlags.Instance | BindingFlags.Public))
        {
            if (property.SetMethod?.IsPublic == true && property.GetIndexParameters().Length == 0
                && names.TryGetValue(property.Name, out int index))
                fields.Add((property, index));
        }
    }

    public T Read(IDataRecord row)
    {
        var entity = new T();
        foreach (var (property, index) in fields)
        {
            Type declared = property.PropertyType;
            Type target = Nullable.GetUnderlyingType(declared) ?? declared;
            if (row.IsDBNull(index))
            {
                if (!declared.IsValueType || target != declared) property.SetValue(entity, null);
                continue;
            }

            object value = row.GetValue(index);
            if (!target.IsInstanceOfType(value))
            {
                value = target.IsEnum ? Enum.Parse(target, value.ToString()!, ignoreCase: true)
                    : target == typeof(Guid) ? Guid.Parse(value.ToString()!)
                    : Convert.ChangeType(value, target, CultureInfo.InvariantCulture);
            }
            property.SetValue(entity, value);
        }
        return entity;
    }
}
