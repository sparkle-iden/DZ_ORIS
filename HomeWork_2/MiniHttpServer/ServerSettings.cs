namespace MiniHttpServer;

public sealed class ServerSettings
{
    public int Port { get; init; }
    public string Path { get; init; } = "";

    public string Prefix
    {
        get
        {
            if (Port is < 1 or > 65535) throw new InvalidDataException("Некорректный порт.");
            string route = Path.Trim('/');
            return $"http://127.0.0.1:{Port}/" + (route.Length == 0 ? "" : route + "/");
        }
    }
}
