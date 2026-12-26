using HttpServer.Models;
using HttpServer.Repositories;

namespace HttpServer.Controllers;

public class HomeController
{
    private readonly ICardRepository _cardRepository =
        new PostgresCardRepository(AppConfig.Instance.ConnectionString);

    private readonly TemplateEngine _templateEngine = new();

    private static string LoadView(string fileName)
    {
        string basePath = Path.Combine(AppContext.BaseDirectory, "Views", fileName);
        if (File.Exists(basePath))
        {
            return File.ReadAllText(basePath);
        }

        return File.ReadAllText(Path.Combine("Views", fileName));
    }

    public string Index()
    {
        var cards = _cardRepository.GetAll();
        string html = LoadView("index.html");

        return _templateEngine.RenderList(html, "Cards", cards);
    }

    public string Card(int id = 1)
    {
        var card = _cardRepository.GetById(id) ?? new Card { Name = "Карта не найдена" };
        string html = LoadView("card.html");

        return _templateEngine.Render(html, card);
    }

    public string Catalog()
    {
        var cards = _cardRepository.GetAll();
        string html = LoadView("catalog.html");

        return _templateEngine.RenderList(html, "Cards", cards);
    }
}