namespace MiniHttpServer.Framework.Configuration;

public sealed class MailSettings
{
    public string Host { get; init; } = "127.0.0.1";
    public int Port { get; init; } = 1025;
    public string From { get; init; } = "";
    public string To { get; init; } = "";
}
