using System.Net;
using System.Net.Sockets;
using System.Text;

namespace MiniHttpServer.Services;

/// <summary>Локальный приёмник учебных сообщений. Не хранит и не пересылает почту.</summary>
internal static class TestSmtpServer
{
    public static async Task RunAsync(int port)
    {
        using var stop = new CancellationTokenSource();
        Console.CancelKeyPress += (_, e) =>
        {
            e.Cancel = true;
            stop.Cancel();
        };

        using var listener = new TcpListener(IPAddress.Loopback, port);
        listener.Start();
        Console.WriteLine($"Учебный SMTP на 127.0.0.1:{port}. Для выхода нажмите Ctrl+C.");
        try
        {
            while (!stop.IsCancellationRequested)
            {
                using var client = await listener.AcceptTcpClientAsync(stop.Token);
                using var timeout = CancellationTokenSource.CreateLinkedTokenSource(stop.Token);
                timeout.CancelAfter(TimeSpan.FromSeconds(10));
                try
                {
                    await ReceiveAsync(client.GetStream(), timeout.Token);
                }
                catch (Exception ex) when (ex is IOException or OperationCanceledException or FormatException)
                {
                    Console.Error.WriteLine("Приём сообщения прерван.");
                }
            }
        }
        catch (OperationCanceledException) when (stop.IsCancellationRequested)
        {
            // Завершение ожидания подключения по Ctrl+C.
        }
    }

    private static async Task ReceiveAsync(NetworkStream stream, CancellationToken token)
    {
        using var reader = new StreamReader(stream, Encoding.ASCII);
        using var writer = new StreamWriter(stream, Encoding.ASCII) { AutoFlush = true, NewLine = "\r\n" };
        await writer.WriteLineAsync("220 localhost SMTP");
        while (await reader.ReadLineAsync(token) is { } line)
        {
            switch (line.Split(' ', 2)[0].ToUpperInvariant())
            {
                case "QUIT":
                    await writer.WriteLineAsync("221 Bye");
                    return;
                case "DATA":
                    await writer.WriteLineAsync("354 End with a dot");
                    if (!await ReadMessageAsync(reader, token))
                    {
                        await writer.WriteLineAsync("552 Invalid message or size limit exceeded");
                        return;
                    }
                    break;
                case "EHLO" or "HELO" or "MAIL" or "RCPT" or "RSET" or "NOOP":
                    break;
                default:
                    await writer.WriteLineAsync("502 Unsupported command");
                    continue;
            }
            await writer.WriteLineAsync("250 OK");
        }
    }

    // EmailService отправляет односоставное письмо в UTF-8 с кодировкой Base64.
    private static async Task<bool> ReadMessageAsync(StreamReader reader, CancellationToken token)
    {
        var body = new StringBuilder();
        bool headers = true;
        int length = 0;
        while (await reader.ReadLineAsync(token) is { } line)
        {
            length += line.Length + 2;
            if (length > 32_768) return false;
            if (line == ".")
            {
                if (headers || body.Length == 0) return false;
                string message = Encoding.UTF8.GetString(Convert.FromBase64String(body.ToString()));
                Console.WriteLine(message);
                return true;
            }
            if (!headers) body.Append(line);
            else if (line.Length == 0) headers = false;
        }
        return false;
    }
}
