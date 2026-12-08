namespace HttpServer.Controllers;

public class AuthController
{
    public string Login(string? login = null, string? password = null)
    {
        // Если зашли просто открыть страницу входа (GET /auth/login) — отдаём HTML-форму
        if (string.IsNullOrEmpty(login) && string.IsNullOrEmpty(password))
        {
            return """
                   <h1>Вход в систему</h1>
                   <form method="POST" action="/auth/login">
                       <label>Логин: <input type="text" name="login" /></label><br/>
                       <label>Пароль: <input type="password" name="password" /></label><br/>
                       <button type="submit">Войти</button>
                   </form>
                   """;
        }

        // Проверяем формат логина и пароля через Validator
        if (!Validator.IsValidLogin(login) || !Validator.IsValidPassword(password))
        {
            return "<h1>Ошибка валидации</h1><p>Неверный формат логина или пароля.</p><a href=\"/auth/login\">Назад</a>";
        }

        // Временная проверка учётных данных админа (до подключения БД)
        if (login == "admin" && password == "Admin123")
        {
            string token = SessionManager.Instance.CreateSession(login, "Admin");
            AuthContext.NewSessionToken = token;
            return "<h1>Вход выполнен</h1><p>Добро пожаловать, admin! <a href=\"/admin\">Перейти в админку</a></p>";
        }

        return "<h1>Неверные данные</h1><p>Логин или пароль не подошли.</p><a href=\"/auth/login\">Попробовать снова</a>";
    }

    public string Logout()
    {
        AuthContext.ClearSession = true;
        return "<h1>Выход выполнен</h1><p><a href=\"/auth/login\">Войти снова</a></p>";
    }
}