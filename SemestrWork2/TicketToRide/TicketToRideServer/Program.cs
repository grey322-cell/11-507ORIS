using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using TicketToRide.Shared;

var listener = new TcpListener(IPAddress.Any, 5000);
listener.Start();
Console.WriteLine("Сервер запущен на порту 5000...");

var clients = new List<StreamWriter>();
var gameState = new GameState();
// TODO: инициализировать список маршрутов (Routes) в gameState

while (true)
{
    var tcpClient = await listener.AcceptTcpClientAsync();
    _ = HandleClientAsync(tcpClient); // Обработка каждого клиента в отдельной задаче
}

async Task HandleClientAsync(TcpClient client)
{
    using var stream = client.GetStream();
    using var reader = new StreamReader(stream);
    using var writer = new StreamWriter(stream) { AutoFlush = true };

    lock (clients) clients.Add(writer);

    try
    {
        while (true)
        {
            var line = await reader.ReadLineAsync();
            if (line == null) break; // Клиент отключился

            var msg = JsonSerializer.Deserialize<NetworkMessage>(line);
            if (msg == null) continue;

            // Обработка команды (упрощенно)
            lock (gameState)
            {
                if (msg.Type == MessageType.Join)
                {
                    var name = JsonSerializer.Deserialize<string>(msg.PayloadJson) ?? "Player";
                    gameState.Players.Add(new PlayerState { Name = name });
                    gameState.StatusMessage = $"Подключился {name}";
                }
                else if (msg.Type == MessageType.StartGame && !gameState.IsStarted)
                {
                    gameState.IsStarted = true;
                    gameState.StatusMessage = "Игра началась!";
                }
            }

            await BroadcastStateAsync();
        }
    }
    finally
    {
        lock (clients) clients.Remove(writer);
        client.Close();
    }
}

async Task BroadcastStateAsync()
{
    var json = JsonSerializer.Serialize(new NetworkMessage
    {
        Type = MessageType.StateUpdate,
        PayloadJson = JsonSerializer.Serialize(gameState)
    });

    List<StreamWriter> snapshot;
    lock (clients) snapshot = clients.ToList();

    foreach (var w in snapshot)
    {
        try { await w.WriteLineAsync(json); } catch { }
    }
}