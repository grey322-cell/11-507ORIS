namespace HttpServer.Models;

public class Card
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string UnitType { get; set; } = "entity"; // entity\mech
    public int? RaceId { get; set; }
    public int? MechId { get; set; }
    public string CategoryName { get; set; } = string.Empty; 
    public short AttackRating { get; set; }
    public short MoveRating { get; set; }
    public bool IsHolo { get; set; }
}