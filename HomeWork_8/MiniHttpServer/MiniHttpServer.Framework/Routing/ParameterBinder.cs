using System.Collections.Specialized;
using System.Globalization;
using System.Net;
using System.Reflection;
using System.Text;
using System.Web;

namespace MiniHttpServer.Framework.Routing;

public static class ParameterBinder
{
    private const int MaxBodyBytes = 16 * 1024;

    public static async Task<object?[]> ReadAsync(HttpListenerRequest request, MethodInfo method)
    {
        if (request.HttpMethod == "GET") return Bind(method, request.QueryString);
        if (!request.HasEntityBody) return Bind(method, new NameValueCollection());

        var type = request.ContentType?.Split(';')[0].Trim();
        if (!string.Equals(type, "application/x-www-form-urlencoded", StringComparison.OrdinalIgnoreCase)
            || request.ContentLength64 > MaxBodyBytes) throw new FormatException();

        var buffer = new byte[MaxBodyBytes + 1];
        int length = await request.InputStream.ReadAtLeastAsync(buffer, buffer.Length, throwOnEndOfStream: false);
        if (length > MaxBodyBytes) throw new FormatException();
        return Bind(method, ParseForm(Encoding.UTF8.GetString(buffer, 0, length)));
    }

    public static NameValueCollection ParseForm(string body) => HttpUtility.ParseQueryString(body);

    public static object?[] Bind(MethodInfo method, NameValueCollection values)
    {
        var parameters = method.GetParameters();
        var result = new object?[parameters.Length];
        for (int i = 0; i < parameters.Length; i++)
        {
            var parameter = parameters[i];
            string[]? fields = values.GetValues(parameter.Name);
            if (fields is not { Length: 1 } || string.IsNullOrWhiteSpace(fields[0]))
                throw new FormatException($"Ожидалось одно значение {parameter.Name}.");

            try
            {
                result[i] = Convert.ChangeType(fields[0], parameter.ParameterType, CultureInfo.InvariantCulture);
            }
            catch (Exception ex) when (ex is OverflowException or InvalidCastException)
            {
                throw new FormatException($"Неверный тип {parameter.Name}.", ex);
            }
        }
        return result;
    }
}
