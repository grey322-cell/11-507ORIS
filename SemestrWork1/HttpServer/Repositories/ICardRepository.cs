using HttpServer.Models;

namespace HttpServer.Repositories;

public interface ICardRepository
{
    List<Card> GetAll();
    Card? GetById(int id);
    void Add(Card card);
    void Update(Card card);
    void Delete(int id);
}
