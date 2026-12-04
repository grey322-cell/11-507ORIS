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
        
        string fullControllerName = char.ToUpper(controllerName[0]) + controllerName.Substring(1).ToLower() + "Controller";
        string formattedMethodName = char.ToUpper(methodName[0]) + methodName.Substring(1).ToLower();

        Type? controllerType = Assembly.GetExecutingAssembly()
            .GetTypes()
            .FirstOrDefault(t => t.Name == fullControllerName);
        if (controllerType == null)
        {
            return null;
        }
        
        MethodInfo? method = controllerType.GetMethod(formattedMethodName);
        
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
                args[i] = Convert.ChangeType(rawValue, param.ParameterType);
            }
            else if (param.HasDefaultValue)
            {
                args[i] = param.DefaultValue;
            }
            else
            {
                args[i] = param.ParameterType.IsValueType ? Activator.CreateInstance(param.ParameterType) : null;
            }
        }
        
        
        if (method == null)
        {
            return null;
        }
        
        object? controllerInstance = Activator.CreateInstance(controllerType);
        object? result = method.Invoke(controllerInstance, args);
        
        return result?.ToString();
    }
    
    private Dictionary<string, string> ParseQuery(string query)
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        if (string.IsNullOrWhiteSpace(query)) return result;
        
        string[] pairs = query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries);

        foreach (string pair in pairs)
        {
            string[] kv = pair.Split('=', 2);
            string key = Uri.UnescapeDataString(kv[0]);
            string value = kv.Length > 1 ? Uri.UnescapeDataString(kv[1]) : string.Empty;

            result[key] = value;
        }

        return result;
    }
}
