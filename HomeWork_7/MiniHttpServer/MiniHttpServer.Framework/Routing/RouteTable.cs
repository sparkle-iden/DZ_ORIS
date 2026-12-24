using System.Reflection;
using MiniHttpServer.Framework.Attributes;

namespace MiniHttpServer.Framework.Routing;

public sealed class RouteTable
{
    private readonly Dictionary<string, MethodInfo> actions = new(StringComparer.OrdinalIgnoreCase);

    public RouteTable(Assembly assembly)
    {
        const string suffix = "Controller";
        foreach (var type in assembly.GetTypes())
        {
            if (type.IsAbstract || !type.IsDefined(typeof(ControllerAttribute))
                || !type.Name.EndsWith(suffix, StringComparison.Ordinal)) continue;

            string name = type.Name[..^suffix.Length];
            foreach (var method in type.GetMethods(BindingFlags.Instance | BindingFlags.Public))
            {
                string path = $"/{name}/{method.Name}";
                if (method.IsDefined(typeof(GetAttribute))) actions.Add("GET " + path, method);
                if (method.IsDefined(typeof(PostAttribute))) actions.Add("POST " + path, method);
            }
        }
    }

    public MethodInfo? Find(string verb, string path) =>
        actions.GetValueOrDefault(verb + " " + path.TrimEnd('/'));
}
