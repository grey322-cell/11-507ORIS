using System.Text.Json;
using HttpServer;

var config = AppConfig.Instance;

var server = new HttpServer.HttpServer(config.Address, config.StaticDirectory);
await server.StartAsync();
