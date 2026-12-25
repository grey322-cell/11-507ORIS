namespace TicketToRideShared;

public enum MessageType
{
    Join,       // Клиент -> Сервер: вход в игру (передает имя)
    StartGame,  // Клиент -> Сервер: старт партии
    DrawCards,  // Клиент -> Сервер: взять 2 карты из колоды
    ClaimRoute, // Клиент -> Сервер: построить перегон (передает Id маршрута)
    StateUpdate,// Сервер -> Клиенты: полное актуальное состояние игры
    Error       // Сервер -> Клиент: текст ошибки (не твой ход, мало карт и т.д.)
}

public class NetworkMessage
{
    public MessageType Type { get; set; }
    public string PayloadJson { get; set; } = string.Empty;
}