using HttpServer.Models;
using HttpServer.Repositories;
namespace HttpServer.Controllers;

public class HomeController
{
    private readonly ICardRepository _cardRepository = new PostgresCardRepository(AppConfig.Instance.ConnectionString);
    public string Index()
    {
        string filePath = Path.Combine("Views", "index.html");
        return File.ReadAllText(filePath);
    }
    
    public string Card(int id = 1)
    {
        var card = _cardRepository.GetById(id) ?? new Card { Name = "Карта не найдена" };

        string html = File.ReadAllText(Path.Combine("Views", "card.html"));
        var templateEngine = new TemplateEngine();

        return templateEngine.Render(html, card);
    }

    public string Catalog()
    {
        var cards = _cardRepository.GetAll();

        string html = File.ReadAllText(Path.Combine("Views", "catalog.html"));
        var templateEngine = new TemplateEngine();

        return templateEngine.RenderList(html, "Cards", cards);
    }
}