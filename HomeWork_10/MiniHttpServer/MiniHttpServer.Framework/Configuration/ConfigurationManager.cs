using System.Text.Json;

namespace MiniHttpServer.Framework.Configuration;

public sealed class ConfigurationManager
{
    private static readonly Lazy<ConfigurationManager> instance = new(() => new());
    public static ConfigurationManager Instance => instance.Value;
    public ServerSettings Settings { get; }

    private ConfigurationManager()
    {
        string json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "settings.json"));
        Settings = JsonSerializer.Deserialize<ServerSettings>(json)
            ?? throw new InvalidDataException("Не удалось прочитать settings.json.");
    }
}
