using System.Text.Json;

namespace MiniHttpServer.Framework.Results;

public sealed class JsonResult(object data, int statusCode = 200)
    : ContentResult(JsonSerializer.Serialize(data), "application/json; charset=utf-8", statusCode);
