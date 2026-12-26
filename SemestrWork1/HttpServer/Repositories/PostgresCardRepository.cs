using System.Text;
using HttpServer.Data;
using HttpServer.Models;

namespace HttpServer.Repositories;

public sealed class FilterOptionDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
}

public class PostgresCardRepository : ICardRepository
{
    private readonly MiniOrm _orm;

    private static readonly Dictionary<string, string> SortWhitelist = new(StringComparer.OrdinalIgnoreCase)
    {
        ["id"] = "c.id",
        ["name"] = "c.name",
        ["attack_rating"] = "c.attack_rating",
        ["move_rating"] = "c.move_rating",
        ["unit_type"] = "c.unit_type"
    };

    private const string BaseSelectSql = """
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
        """;

    public PostgresCardRepository(string connectionString)
    {
        _orm = new MiniOrm(connectionString);
    }

    public List<Card> GetAll()
    {
        return _orm.Query<Card>($"{BaseSelectSql}\nORDER BY c.id;");
    }

    public Card? GetById(int id)
    {
        return _orm.Query<Card>($"{BaseSelectSql}\nWHERE c.id = @id;", ("@id", id)).FirstOrDefault();
    }

    public List<FilterOptionDto> GetRaces()
    {
        const string sql = "SELECT id AS Id, name AS Name, code AS Code FROM races ORDER BY name;";
        return _orm.Query<FilterOptionDto>(sql);
    }

    public List<FilterOptionDto> GetMechs()
    {
        const string sql = "SELECT id AS Id, name AS Name, code AS Code FROM mechs ORDER BY name;";
        return _orm.Query<FilterOptionDto>(sql);
    }

    public List<Card> SearchCards(
        string? typeKind,
        string? typeValue,
        int? minAttack,
        int? minMove,
        string? search,
        string? sortBy,
        string? dir)
    {
        var sql = new StringBuilder(BaseSelectSql);
        sql.Append("\nWHERE 1=1");

        var parameters = new List<(string Name, object? Value)>();

        if (!string.IsNullOrWhiteSpace(typeValue))
        {
            if (string.Equals(typeKind, "race", StringComparison.OrdinalIgnoreCase))
            {
                sql.Append("\n  AND c.unit_type = 'entity' AND r.code = @typeCode");
                parameters.Add(("@typeCode", typeValue.Trim()));
            }
            else if (string.Equals(typeKind, "mech", StringComparison.OrdinalIgnoreCase))
            {
                sql.Append("\n  AND c.unit_type = 'mech' AND m.code = @typeCode");
                parameters.Add(("@typeCode", typeValue.Trim()));
            }
        }

        if (minAttack is >= 0 and <= 5)
        {
            sql.Append("\n  AND c.attack_rating >= @minAttack");
            parameters.Add(("@minAttack", (short)minAttack.Value));
        }

        if (minMove is >= 0 and <= 5)
        {
            sql.Append("\n  AND c.move_rating >= @minMove");
            parameters.Add(("@minMove", (short)minMove.Value));
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            sql.Append("\n  AND c.name ILIKE @search");
            parameters.Add(("@search", $"%{search.Trim()}%"));
        }

        string orderColumn = !string.IsNullOrWhiteSpace(sortBy) && SortWhitelist.TryGetValue(sortBy, out var col)
            ? col
            : "c.id";

        string orderDir = string.Equals(dir, "desc", StringComparison.OrdinalIgnoreCase)
            ? "DESC"
            : "ASC";

        sql.Append($"\nORDER BY {orderColumn} {orderDir}, c.id ASC;");

        return _orm.Query<Card>(sql.ToString(), parameters.ToArray());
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