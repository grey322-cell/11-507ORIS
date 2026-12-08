using System.Collections.Concurrent;

namespace HttpServer;

public class UserSession
{
    public string Login { get; set; } = string.Empty;
    public string Role { get; set; } = "User"; // "User" или "Admin"
}

public class SessionManager
{
    private static readonly Lazy<SessionManager> _lazy =
        new Lazy<SessionManager>(() => new SessionManager());

    public static SessionManager Instance => _lazy.Value;

    // Потокобезопасный словарь: Ключ = случайный токен из Cookie, Значение = данные пользователя
    private readonly ConcurrentDictionary<string, UserSession> _sessions = new();

    private SessionManager() { }

    // Создаёт новую сессию при входе и возвращает уникальный токен для Cookie
    public string CreateSession(string login, string role)
    {
        string token = Guid.NewGuid().ToString();
        _sessions[token] = new UserSession { Login = login, Role = role };
        return token;
    }

    // Достаёт данные пользователя по токену из Cookie (или null, если не залогинен)
    public UserSession? GetSession(string? token)
    {
        if (string.IsNullOrWhiteSpace(token)) return null;
        _sessions.TryGetValue(token, out var session);
        return session;
    }

    // Удаляет сессию при нажатии кнопки «Выйти»
    public void RemoveSession(string? token)
    {
        if (!string.IsNullOrWhiteSpace(token))
        {
            _sessions.TryRemove(token, out _);
        }
    }
}