using System.Net;
using System.Text;

namespace MiniHttpServer;

public sealed class HttpServer : IDisposable
{
    private readonly HttpListener listener = new();
    private volatile bool stopped;

    public async Task Start()
    {
        try
        {
            var settings = ConfigurationManager.Instance.Settings;
            var prefix = settings.Prefix;
            listener.Prefixes.Add(prefix);
            listener.Start();
            Console.WriteLine($"Запущен {prefix}  |  Для остановки введите stop");

            while (listener.IsListening)
            {
                var context = await listener.GetContextAsync();
                await ProcessAsync(context);
            }
        }
        catch (Exception ex) when (stopped && ex is HttpListenerException or ObjectDisposedException)
        {
            // Stop прерывает ожидание GetContextAsync.
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Ошибка запуска или приёма запроса: {ex.Message}");
            Environment.ExitCode = 1;
        }
        finally
        {
            Stop();
        }
    }

    private async Task ProcessAsync(HttpListenerContext context)
    {
        var response = context.Response;
        try
        {
            Console.WriteLine($"{context.Request.HttpMethod} {context.Request.Url?.AbsolutePath}");
            if (!await StaticFile.TrySendAsync(context, ConfigurationManager.Instance.Settings.StaticRoot))
            {
                response.StatusCode = 404;
                var bytes = Encoding.UTF8.GetBytes("404 Not Found");
                response.ContentType = "text/plain; charset=utf-8";
                response.ContentLength64 = bytes.Length;
                if (context.Request.HttpMethod != "HEAD") await response.OutputStream.WriteAsync(bytes);
            }
            Console.WriteLine($"Ответ {response.StatusCode}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Ошибка запроса: {ex.Message}");
            try
            {
                response.StatusCode = 500;
                response.ContentLength64 = 0;
            }
            catch (InvalidOperationException) { response.Abort(); }
        }
        finally
        {
            response.Close();
        }
    }

    public void Stop()
    {
        if (!listener.IsListening) return;
        stopped = true;
        listener.Stop();
        Console.WriteLine("Сервер остановлен.");
    }

    public void Dispose() => listener.Close();
}
