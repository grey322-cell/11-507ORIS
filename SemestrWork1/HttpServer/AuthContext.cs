namespace HttpServer;

public static class AuthContext
{
    // AsyncLocal изолирует данные строго внутри одного асинхронного HTTP-запроса,
    // чтобы два одновременных посетителя не перепутали свои сессии
    private static readonly AsyncLocal<UserSession?> _currentUser = new();
    private static readonly AsyncLocal<string?> _currentSessionToken = new();
    private static readonly AsyncLocal<string?> _newSessionToken = new();
    private static readonly AsyncLocal<bool> _clearSession = new();

    public static UserSession? CurrentUser
    {
        get => _currentUser.Value;
        set => _currentUser.Value = value;
    }

    public static string? CurrentSessionToken
    {
        get => _currentSessionToken.Value;
        set => _currentSessionToken.Value = value;
    }

    public static string? NewSessionToken
    {
        get => _newSessionToken.Value;
        set => _newSessionToken.Value = value;
    }

    public static bool ClearSession
    {
        get => _clearSession.Value;
        set => _clearSession.Value = value;
    }
}