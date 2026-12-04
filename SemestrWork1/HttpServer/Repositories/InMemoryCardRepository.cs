using HttpServer.Models;

namespace HttpServer.Repositories;

public class InMemoryCardRepository : ICardRepository
{
    private static readonly Lazy<InMemoryCardRepository> _lazy =
        new Lazy<InMemoryCardRepository>(() => new InMemoryCardRepository());

    public static InMemoryCardRepository Instance => _lazy.Value;

    private readonly List<Card> _cards;

    private InMemoryCardRepository()
    {
        _cards = new List<Card>
        {
            new Card
            {
                Id = 1,
                Name = "Дарт Вейдер",
                Rarity = "Легендарная",
                Description = "Тёмный лорд ситхов и верховный главнокомандующий имперским флотом.",
                ImageUrl = "/images/google.png"
            },
            new Card
            {
                Id = 2,
                Name = "Люк Скайуокер",
                Rarity = "Редкая",
                Description = "Рыцарь-джедай, уничтоживший первую Звезду Смерти.",
                ImageUrl = "/images/google.png"
            },
            new Card
            {
                Id = 3,
                Name = "Штурмовик",
                Rarity = "Обычная",
                Description = "Элитный пехотинец Галактической Империи в белой броне.",
                ImageUrl = "/images/google.png"
            }
        };
    }

    public List<Card> GetAll() => _cards;

    public Card? GetById(int id) => _cards.FirstOrDefault(c => c.Id == id);
    
    public void Add(Card card)
    {
        // Автоматически выдаём следующий свободный Id (если список пуст — 1, иначе максимум + 1)
        int nextId = _cards.Count > 0 ? _cards.Max(c => c.Id) + 1 : 1;
        card.Id = nextId;
        _cards.Add(card);
    }

    public void Update(Card updatedCard)
    {
        var existingCard = GetById(updatedCard.Id);
        if (existingCard == null) return;

        existingCard.Name = updatedCard.Name;
        existingCard.Description = updatedCard.Description;
        existingCard.ImageUrl = updatedCard.ImageUrl;
        //existingCard.RarityId = updatedCard.RarityId;
        existingCard.Rarity = updatedCard.Rarity;
    }

    public void Delete(int id)
    {
        var card = GetById(id);
        if (card != null)
        {
            _cards.Remove(card);
        }
    }
}