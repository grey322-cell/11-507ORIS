using System.Text.RegularExpressions;

namespace HttpServer;

public static class Validator
{
    // Логин: только латинские буквы, цифры и подчёркивание, от 3 до 20 символов
    public static bool IsValidLogin(string? login)
    {
        if (string.IsNullOrWhiteSpace(login)) return false;
        return Regex.IsMatch(login, @"^[a-zA-Z0-9_]{3,20}$");
    }

    // Email: стандартный формат вида name@domain.ru
    public static bool IsValidEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email)) return false;
        return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    }

    // Пароль: минимум 6 символов, хотя бы одна буква и одна цифра
    public static bool IsValidPassword(string? password)
    {
        if (string.IsNullOrWhiteSpace(password)) return false;
        return Regex.IsMatch(password, @"^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d@$!%*#?&]{6,}$");
    }
}