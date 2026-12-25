namespace TicketToRideShared;

public enum CardColor { Red, Blue, Green, Yellow, Black, White, Orange, Pink, Locomotive }

public class RouteInfo
{
    public int Id { get; set; }
    public string CityA { get; set; } = string.Empty;
    public string CityB { get; set; } = string.Empty;
    public int Length { get; set; }
    public CardColor Color { get; set; }
    public string? OwnerPlayerId { get; set; } // null, если перегон еще свободен
}

public class PlayerState
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public int Score { get; set; }
    public int TrainsLeft { get; set; } = 20; // Для быстрого теста/партии можно уменьшить с 45 до 20
    public Dictionary<CardColor, int> Hand { get; set; } = new();
}

public class GameState
{
    public bool IsStarted { get; set; }
    public int CurrentPlayerIndex { get; set; }
    public List<PlayerState> Players { get; set; } = new();
    public List<RouteInfo> Routes { get; set; } = new();
    public string StatusMessage { get; set; } = "Ожидание игроков...";
}