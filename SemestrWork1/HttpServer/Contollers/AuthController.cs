using HttpServer.Data;
using HttpServer.Models;

namespace HttpServer.Controllers;

public class AuthController
{
    private readonly TemplateEngine _templateEngine = new();

    public string Login(string? login = null, string? password = null)
    {
        // GET /auth/login без параметров — отдаём чистую форму
        if (login is null && password is null)
        {
            return RenderLoginPage(error: string.Empty, loginValue: string.Empty);
        }

        string normalizedLogin = (login ?? string.Empty).Trim();
        string rawPassword = password ?? string.Empty;

        // 1. Валидация формата до запроса в БД
        if (!Validator.IsValidLogin(normalizedLogin) || !Validator.IsValidPassword(rawPassword))
        {
            return RenderLoginPage(
                error: "Неверный формат логина или пароля.",
                loginValue: normalizedLogin
            );
        }

        // 2. Поиск пользователя в PostgreSQL через MiniOrm (без email)
        var orm = new MiniOrm(AppConfig.Instance.ConnectionString);
        var user = orm.Query<User>(
            "SELECT id AS Id, login AS Login, password_hash AS PasswordHash, role AS Role FROM users WHERE login = @login LIMIT 1",
            ("@login", normalizedLogin)
        ).FirstOrDefault();

        if (user is null)
        {
            return RenderLoginPage(
                error: "Неверный логин или пароль.",
                loginValue: normalizedLogin
            );
        }

        // 3. Проверка пароля через pgcrypto crypt в БД
        var check = orm.Query<PasswordCheckResult>(
            """
            SELECT (password_hash = crypt(@password, password_hash)) AS IsValid
            FROM users
            WHERE id = @id
            LIMIT 1;
            """,
            ("@id", user.Id),
            ("@password", rawPassword)
        ).FirstOrDefault();

        if (check is null || !check.IsValid)
        {
            return RenderLoginPage(
                error: "Неверный логин или пароль.",
                loginValue: normalizedLogin
            );
        }

        // 4. Создаём сессию и передаём токен в HttpServer для установки HttpOnly cookie session_id
        string token = SessionManager.Instance.CreateSession(user.Login, user.Role);
        AuthContext.NewSessionToken = token;

        return """
               <!DOCTYPE html>
               <html lang="ru">
               <head>
                   <meta charset="UTF-8">
                   <meta http-equiv="refresh" content="0;url=/admin">
                   <title>Вход выполнен</title>
               </head>
               <body>
                   <p>Вход выполнен. <a href="/admin">Перейти в админ-панель</a></p>
               </body>
               </html>
               """;
    }

    public string Logout()
    {
        // Удаляем текущую сессию из памяти сервера по токену из AuthContext
        SessionManager.Instance.RemoveSession(AuthContext.CurrentSessionToken);
        AuthContext.ClearSession = true;

        return RenderLoginPage(
            error: "Вы вышли из системы.",
            loginValue: string.Empty
        );
    }

    private string RenderLoginPage(string error, string loginValue)
    {
        string viewPath = Path.Combine(AppContext.BaseDirectory, "Views", "login.html");
        if (!File.Exists(viewPath))
        {
            viewPath = Path.Combine("Views", "login.html");
        }

        if (!File.Exists(viewPath))
        {
            return string.Empty;
        }

        string template = File.ReadAllText(viewPath);

        return _templateEngine.Render(template, new LoginViewModel
        {
            Error = error,
            Login = loginValue,
            HasError = string.IsNullOrEmpty(error) ? "false" : "true"
        });
    }

    private sealed class LoginViewModel
    {
        public string Error { get; set; } = string.Empty;
        public string Login { get; set; } = string.Empty;
        public string HasError { get; set; } = "false";
    }

    private sealed class PasswordCheckResult
    {
        public bool IsValid { get; set; }
    }
}
