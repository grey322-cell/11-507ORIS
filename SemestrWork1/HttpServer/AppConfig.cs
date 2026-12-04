using System.Text.Json;

namespace HttpServer; 

public class AppConfig
{

    private static readonly Lazy<AppConfig> _lazy = new Lazy<AppConfig>(() => new AppConfig());
    public static AppConfig Instance => _lazy.Value;
    
    public string Address { get; private set; } = string.Empty;
    public string StaticDirectory { get; private set; } = string.Empty;
    public string ConnectionString { get; private set; } = string.Empty;
    
    private AppConfig()
    {
        string json = File.ReadAllText("settings.json");
        using JsonDocument doc = JsonDocument.Parse(json);
        JsonElement root = doc.RootElement;

        Address = root.GetProperty("Address").GetString() ?? "http://localhost:5000/";
        StaticDirectory = root.GetProperty("StaticDirectory").GetString() ?? "static";
        ConnectionString = root.GetProperty("ConnectionString").GetString() ?? string.Empty;
    }
}