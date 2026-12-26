namespace HttpServer.Controllers;

public class AdminController
{
    public string Index()
    {
        string viewPath = Path.Combine(AppContext.BaseDirectory, "Views", "adminConsole.html");
        if (!File.Exists(viewPath))
        {
            viewPath = Path.Combine("Views", "adminConsole.html");
        }

        return File.Exists(viewPath) ? File.ReadAllText(viewPath) : string.Empty;
    }
}