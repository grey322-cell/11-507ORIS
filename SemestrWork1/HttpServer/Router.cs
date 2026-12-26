using System.Reflection;

namespace HttpServer;

public class Router
{
    public string? Route(string urlPath, string urlQuery = "", string body = "")
    {
        string[] parts = urlPath.Trim('/').Split('/', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length > 2)
        {
            return null;
        }

        string controllerName = parts.Length > 0 ? parts[0] : "home";
        string methodName = parts.Length > 1 ? parts[1] : "index";

        string fullControllerName = char.ToUpperInvariant(controllerName[0]) + controllerName[1..].ToLowerInvariant() + "Controller";
        string formattedMethodName = char.ToUpperInvariant(methodName[0]) + methodName[1..].ToLowerInvariant();

        Type? controllerType = Assembly.GetExecutingAssembly()
            .GetTypes()
            .FirstOrDefault(t => t.Name == fullControllerName);

        if (controllerType == null)
        {
            return null;
        }

        MethodInfo? method = GetUniqueMethod(controllerType, formattedMethodName);
        if (method == null)
        {
            return null;
        }

        var requestParams = ParseQuery(urlQuery);
        if (!string.IsNullOrWhiteSpace(body))
        {
            var bodyParams = ParseQuery(body);
            foreach (var kv in bodyParams)
            {
                requestParams[kv.Key] = kv.Value;
            }
        }

        ParameterInfo[] parameters = method.GetParameters();
        object?[] args = new object?[parameters.Length];

        for (int i = 0; i < parameters.Length; i++)
        {
            ParameterInfo param = parameters[i];

            if (param.Name != null && requestParams.TryGetValue(param.Name, out string? rawValue))
            {
                args[i] = ConvertParam(rawValue, param.ParameterType);
            }
            else if (param.HasDefaultValue)
            {
                args[i] = param.DefaultValue;
            }
            else
            {
                args[i] = param.ParameterType.IsValueType
                    ? Activator.CreateInstance(param.ParameterType)
                    : null;
            }
        }

        object? controllerInstance = Activator.CreateInstance(controllerType);
        object? result = method.Invoke(controllerInstance, args);

        return result?.ToString();
    }

    private static MethodInfo? GetUniqueMethod(Type controllerType, string methodName)
    {
        try
        {
            return controllerType.GetMethod(methodName);
        }
        catch (AmbiguousMatchException)
        {
            return controllerType
                .GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .FirstOrDefault(m => m.Name == methodName);
        }
    }

    private static object? ConvertParam(string rawValue, Type targetType)
    {
        Type nonNullable = Nullable.GetUnderlyingType(targetType) ?? targetType;

        if (nonNullable == typeof(string))
        {
            return rawValue;
        }

        if (string.IsNullOrWhiteSpace(rawValue))
        {
            return targetType.IsValueType ? Activator.CreateInstance(targetType) : null;
        }

        if (nonNullable == typeof(bool))
        {
            if (rawValue.Equals("on", StringComparison.OrdinalIgnoreCase) ||
                rawValue.Equals("true", StringComparison.OrdinalIgnoreCase) ||
                rawValue == "1")
            {
                return true;
            }

            if (rawValue.Equals("off", StringComparison.OrdinalIgnoreCase) ||
                rawValue.Equals("false", StringComparison.OrdinalIgnoreCase) ||
                rawValue == "0")
            {
                return false;
            }
        }

        if (nonNullable.IsEnum)
        {
            return Enum.Parse(nonNullable, rawValue, ignoreCase: true);
        }

        try
        {
            return Convert.ChangeType(rawValue, nonNullable);
        }
        catch (FormatException)
        {
            return targetType.IsValueType ? Activator.CreateInstance(targetType) : null;
        }
    }

    private Dictionary<string, string> ParseQuery(string query)
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        if (string.IsNullOrWhiteSpace(query))
        {
            return result;
        }

        string[] pairs = query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries);

        foreach (string pair in pairs)
        {
            string[] kv = pair.Split('=', 2);
            string key = Uri.UnescapeDataString(kv[0].Replace('+', ' '));
            string value = kv.Length > 1 ? Uri.UnescapeDataString(kv[1].Replace('+', ' ')) : string.Empty;

            result[key] = value;
        }

        return result;
    }
}