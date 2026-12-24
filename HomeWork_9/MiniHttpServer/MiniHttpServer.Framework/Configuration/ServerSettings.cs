namespace MiniHttpServer.Framework.Configuration;

public sealed class ServerSettings
{
    public int Port { get; init; }
    public string Path { get; init; } = "";

    public string PublicDirectoryPath { get; init; } = "static";
    public string StaticRoot => System.IO.Path.GetFullPath(PublicDirectoryPath, AppContext.BaseDirectory);
    public MailSettings Mail { get; init; } = new();
    public string DatabaseProvider { get; init; } = "SQLite";
    public string ConnectionString { get; init; } = "";
    public string RequestPath(Uri url)
    {
        string prefix = Path.Trim('/');
        return prefix.Length == 0 ? url.AbsolutePath : url.AbsolutePath[(prefix.Length + 1)..];
    }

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
