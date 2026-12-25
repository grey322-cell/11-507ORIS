using HttpServer.Data;
using HttpServer.Models;

namespace HttpServer.Repositories;

public class PostgresCardRepository : ICardRepository
{
    private readonly MiniOrm _orm;

    public PostgresCardRepository(string connectionString)
    {
        _orm = new MiniOrm(connectionString);
    }

    public List<Card> GetAll()
    {
        const string sql = """
            SELECT
                c.id            AS Id,
                c.name          AS Name,
                c.description   AS Description,
                c.image_url     AS ImageUrl,
                c.unit_type     AS UnitType,
                c.race_id       AS RaceId,
                c.mech_id       AS MechId,
                COALESCE(r.name, m.name, '') AS CategoryName,
                c.attack_rating AS AttackRating,
                c.move_rating   AS MoveRating,
                c.is_holo       AS IsHolo
            FROM cards c
            LEFT JOIN races r ON r.id = c.race_id
            LEFT JOIN mechs m ON m.id = c.mech_id
            ORDER BY c.id;
            """;

        return _orm.Query<Card>(sql);
    }

    public Card? GetById(int id)
    {
        const string sql = """
            SELECT
                c.id            AS Id,
                c.name          AS Name,
                c.description   AS Description,
                c.image_url     AS ImageUrl,
                c.unit_type     AS UnitType,
                c.race_id       AS RaceId,
                c.mech_id       AS MechId,
                COALESCE(r.name, m.name, '') AS CategoryName,
                c.attack_rating AS AttackRating,
                c.move_rating   AS MoveRating,
                c.is_holo       AS IsHolo
            FROM cards c
            LEFT JOIN races r ON r.id = c.race_id
            LEFT JOIN mechs m ON m.id = c.mech_id
            WHERE c.id = @id;
            """;

        return _orm.Query<Card>(sql, ("@id", id)).FirstOrDefault();
    }

    public void Add(Card card)
    {
        const string sql = """
            INSERT INTO cards (name, description, image_url, unit_type, race_id, mech_id, attack_rating, move_rating, is_holo)
            VALUES (@name, @description, @image_url, @unit_type, @race_id, @mech_id, @attack_rating, @move_rating, @is_holo);
            """;

        _orm.Execute(sql,
            ("@name", card.Name),
            ("@description", card.Description),
            ("@image_url", card.ImageUrl),
            ("@unit_type", card.UnitType),
            ("@race_id", card.RaceId),
            ("@mech_id", card.MechId),
            ("@attack_rating", card.AttackRating),
            ("@move_rating", card.MoveRating),
            ("@is_holo", card.IsHolo));
    }

    public void Update(Card card)
    {
        const string sql = """
            UPDATE cards
            SET name = @name,
                description = @description,
                image_url = @image_url,
                unit_type = @unit_type,
                race_id = @race_id,
                mech_id = @mech_id,
                attack_rating = @attack_rating,
                move_rating = @move_rating,
                is_holo = @is_holo
            WHERE id = @id;
            """;

        _orm.Execute(sql,
            ("@id", card.Id),
            ("@name", card.Name),
            ("@description", card.Description),
            ("@image_url", card.ImageUrl),
            ("@unit_type", card.UnitType),
            ("@race_id", card.RaceId),
            ("@mech_id", card.MechId),
            ("@attack_rating", card.AttackRating),
            ("@move_rating", card.MoveRating),
            ("@is_holo", card.IsHolo));
    }

    public void Delete(int id)
    {
        const string sql = "DELETE FROM cards WHERE id = @id;";
        _orm.Execute(sql, ("@id", id));
    }
}