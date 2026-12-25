using Npgsql;
using HttpServer;
namespace HttpServer.Data;

public class DbExecutor
{
    private readonly string _connectionString;

    public DbExecutor(string? connectionString = null)
    {
        _connectionString = string.IsNullOrWhiteSpace(connectionString)
            ? AppConfig.Instance.ConnectionString
            : connectionString;
    }

    public NpgsqlConnection CreateConnection() => new NpgsqlConnection(_connectionString);
}


