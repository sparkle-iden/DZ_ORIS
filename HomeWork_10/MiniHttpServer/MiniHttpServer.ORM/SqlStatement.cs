using System.Data;
using System.Data.Common;

namespace MiniHttpServer.ORM;

/// <summary>Значения хранятся отдельно от текста SQL до привязки к команде драйвера.</summary>
public sealed record SqlArgument(string Name, object Value, DbType? Type);

public sealed record SqlStatement(string Text, IReadOnlyList<SqlArgument> Arguments)
{
    internal void Bind(DbCommand command)
    {
        command.CommandText = Text;
        foreach (var argument in Arguments)
        {
            var parameter = command.CreateParameter();
            parameter.ParameterName = argument.Name;
            if (argument.Type.HasValue) parameter.DbType = argument.Type.Value;
            parameter.Value = argument.Value;
            command.Parameters.Add(parameter);
        }
    }
}
