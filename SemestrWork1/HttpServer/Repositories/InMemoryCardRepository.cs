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
                Name = "Люк Скайуокер и бурмалда",
                Description = "Рыцарь-джедай и герой Восстания.",
                ImageUrl = "/images/luke.png",
                UnitType = "entity",
                RaceId = 1,
                MechId = null,
                CategoryName = "Люди",
                AttackRating = 5,
                MoveRating = 4,
                IsHolo = true
            },
            new Card
            {
                Id = 2,
                Name = "Дарт Вейдер",
                Description = "Тёмный лорд ситхов и главнокомандующий имперским флотом.",
                ImageUrl = "/images/vader.png",
                UnitType = "entity",
                RaceId = 1,
                MechId = null,
                CategoryName = "Люди",
                AttackRating = 5,
                MoveRating = 3,
                IsHolo = true
            },
            new Card
            {
                Id = 3,
                Name = "Чубакка",
                Description = "Воин-вуки и второй пилот «Тысячелетнего сокола».",
                ImageUrl = "/images/chewie.png",
                UnitType = "entity",
                RaceId = 3,
                MechId = null,
                CategoryName = "Вуки",
                AttackRating = 4,
                MoveRating = 3,
                IsHolo = false
            },
            new Card
            {
                Id = 4,
                Name = "AT-ST",
                Description = "Лёгкий разведывательный шагоход Империи.",
                ImageUrl = "/images/atst.png",
                UnitType = "mech",
                RaceId = null,
                MechId = 2,
                CategoryName = "Шагоход",
                AttackRating = 4,
                MoveRating = 3,
                IsHolo = false
            },
            new Card
            {
                Id = 5,
                Name = "R2-D2",
                Description = "Незаменимый астромеханик.",
                ImageUrl = "/images/r2d2.png",
                UnitType = "mech",
                RaceId = null,
                MechId = 1,
                CategoryName = "Дроид",
                AttackRating = 1,
                MoveRating = 2,
                IsHolo = false
            }
        };
    }

    public List<Card> GetAll() => _cards;

    public Card? GetById(int id) => _cards.FirstOrDefault(c => c.Id == id);

    public void Add(Card card)
    {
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
        existingCard.UnitType = updatedCard.UnitType;
        existingCard.RaceId = updatedCard.RaceId;
        existingCard.MechId = updatedCard.MechId;
        existingCard.CategoryName = updatedCard.CategoryName;
        existingCard.AttackRating = updatedCard.AttackRating;
        existingCard.MoveRating = updatedCard.MoveRating;
        existingCard.IsHolo = updatedCard.IsHolo;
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