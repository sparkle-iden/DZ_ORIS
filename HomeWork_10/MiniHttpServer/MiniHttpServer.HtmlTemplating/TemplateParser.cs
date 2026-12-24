using System.Text.RegularExpressions;

namespace MiniHttpServer.HtmlTemplating;

internal abstract record Node;
internal sealed record Literal(string Value) : Node;
internal sealed record Variable(string Path) : Node;
internal sealed record Condition(string Path, List<Node> Yes, List<Node> No) : Node;
internal sealed record Loop(string Name, string Path, List<Node> Body) : Node;

internal sealed class TemplateParser(string source)
{
    private static readonly Regex Directive = new(@"\$(?:\$|\{|if|else|endif|foreach|endfor)");
    private static readonly Regex Property = new(@"\A[A-Za-z_]\w*(?:\.[A-Za-z_]\w*)*\z");
    private static readonly Regex Iterator = new(@"\Avar\s+([A-Za-z_]\w*)\s+in\s+(.+)\z");
    private int position;

    public List<Node> Parse()
    {
        var nodes = Block();
        if (position != source.Length) throw Error("Лишняя закрывающая директива");
        return nodes;
    }

    // Рекурсивный вызов завершает только текущий блок. Его закрывает вызывающий код.
    private List<Node> Block()
    {
        var nodes = new List<Node>();
        while (position < source.Length)
        {
            Match next = Directive.Match(source, position);
            int end = next.Success ? next.Index : source.Length;
            if (end > position) nodes.Add(new Literal(source[position..end]));
            position = end;
            if (!next.Success || next.Value is "$else" or "$endif" or "$endfor") break;
            position += next.Length;
            switch (next.Value)
            {
                case "$$":
                    nodes.Add(new Literal("$"));
                    break;
                case "${":
                    nodes.Add(new Variable(PathUntil('}')));
                    break;
                case "$if":
                    Expect("(");
                    string path = PathUntil(')');
                    var yes = Block();
                    List<Node> no = Take("$else") ? Block() : [];
                    Expect("$endif");
                    nodes.Add(new Condition(path, yes, no));
                    break;
                case "$foreach":
                    Expect("(");
                    Match loop = Iterator.Match(Until(')'));
                    if (!loop.Success || !Property.IsMatch(loop.Groups[2].Value))
                        throw Error("Ожидалось $foreach(var item in Items)");
                    var body = Block();
                    Expect("$endfor");
                    nodes.Add(new Loop(loop.Groups[1].Value, loop.Groups[2].Value, body));
                    break;
            }
        }
        return nodes;
    }

    private string PathUntil(char terminal)
    {
        string path = Until(terminal);
        return Property.IsMatch(path) ? path : throw Error($"Неверное имя свойства «{path}»");
    }

    private string Until(char terminal)
    {
        int end = source.IndexOf(terminal, position);
        if (end < 0) throw Error($"Нет символа {terminal}");
        string expression = source[position..end].Trim();
        position = end + 1;
        return expression;
    }

    private bool Take(string directive)
    {
        if (!source.AsSpan(position).StartsWith(directive, StringComparison.Ordinal)) return false;
        position += directive.Length;
        return true;
    }

    private void Expect(string token)
    {
        if (!Take(token)) throw Error($"Ожидалось {token}");
    }

    private FormatException Error(string reason) => new($"{reason}, позиция {position + 1}.");
}
