namespace MiniHttpServer.ORM;

/// <summary>Правила записи идентификаторов и параметров конкретного провайдера.</summary>
public class SqlDialect
{
    public virtual string QuoteIdentifier(string name) => $"\"{name}\"";

    public virtual string ParameterName(int index) => $"@p{index}";

    // Провайдер с позиционными параметрами может возвращать здесь "?" или "$1", "$2" и т. д.
    public virtual string Placeholder(int index) => ParameterName(index);
}
