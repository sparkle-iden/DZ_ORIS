using System.Collections;
using System.Net;
using System.Reflection;
using System.Text;

namespace MiniHttpServer.HtmlTemplating;

public sealed class HtmlTemplateRenderer : IHtmlTemplateRenderer
{
    public string RenderFromFile(string filePath, object dataModel) =>
        RenderFromString(File.ReadAllText(filePath), dataModel);

    public string RenderToFile(string inputFilePath, string outputFilePath, object dataModel)
    {
        string html = RenderFromFile(inputFilePath, dataModel);
        File.WriteAllText(outputFilePath, html);
        return html;
    }

    public string RenderFromString(string htmlTemplate, object dataModel)
    {
        ArgumentNullException.ThrowIfNull(htmlTemplate);
        ArgumentNullException.ThrowIfNull(dataModel);
        var nodes = new TemplateParser(htmlTemplate).Parse();
        var output = new StringBuilder();
        Render(nodes, new Scope(dataModel), output);
        return output.ToString();
    }

    // Вложенный цикл получает свою переменную и сохраняет доступ к внешним.
    private sealed record Scope(object? Value, string? Name = null, Scope? Parent = null)
    {
        public object? Resolve(string path)
        {
            string[] parts = path.Split('.');
            var scope = this;
            while (scope.Parent != null && scope.Name != parts[0])
                scope = scope.Parent;

            object? value = scope.Value;
            int first = scope.Name == parts[0] ? 1 : 0;
            foreach (string part in parts.Skip(first))
            {
                if (value is null) return null;
                var property = value.GetType().GetProperty(part, BindingFlags.Public | BindingFlags.Instance);
                if (property?.GetMethod?.IsPublic != true || property.GetIndexParameters().Length != 0)
                    throw new FormatException($"Не найдено свойство «{part}» в выражении «{path}».");
                value = property.GetValue(value);
            }
            return value;
        }
    }

    private static void Render(IEnumerable<Node> nodes, Scope scope, StringBuilder output)
    {
        foreach (Node node in nodes)
        {
            switch (node)
            {
                case Literal text:
                    output.Append(text.Value);
                    break;
                case Variable variable:
                    output.Append(WebUtility.HtmlEncode(scope.Resolve(variable.Path)?.ToString()));
                    break;
                case Condition condition:
                    if (scope.Resolve(condition.Path) is not bool flag)
                        throw new FormatException($"В $if ожидается bool для «{condition.Path}».");
                    Render(flag ? condition.Yes : condition.No, scope, output);
                    break;
                case Loop loop:
                    var collection = scope.Resolve(loop.Path);
                    if (collection is not IEnumerable items || collection is string)
                        throw new FormatException($"В $foreach ожидается коллекция «{loop.Path}».");
                    foreach (var item in items)
                        Render(loop.Body, new Scope(item, loop.Name, scope), output);
                    break;
            }
        }
    }
}
