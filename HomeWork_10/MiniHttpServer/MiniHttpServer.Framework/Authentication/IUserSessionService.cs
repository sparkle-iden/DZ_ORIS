namespace MiniHttpServer.Framework.Authentication;

/// <summary>Управление сеансами одного экземпляра сервера.</summary>
public interface IUserSessionService
{
    string CreateSession(int userId);
    int? GetUserId(string? sessionId);
    void RemoveSession(string? sessionId);
}
