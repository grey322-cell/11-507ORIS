using System.Reflection;
using Npgsql;

namespace HttpServer.Data;

public class MiniOrm
{
    private readonly string _connectionString;

    public MiniOrm(string connectionString)
    {
        _connectionString = connectionString;
    }

    public List<T> Query<T>(string sql, params (string Name, object? Value)[] parameters) where T : new()
    {
        var result = new List<T>();

        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        using var cmd = new NpgsqlCommand(sql, conn);
        foreach (var (name, value) in parameters)
        {
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        }

        using var reader = cmd.ExecuteReader();
        var props = typeof(T)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .ToDictionary(p => p.Name.ToLowerInvariant(), p => p);

        while (reader.Read())
        {
            var item = new T();
            for (int i = 0; i < reader.FieldCount; i++)
            {
                string colName = reader.GetName(i).Replace("_", "").ToLowerInvariant();
                if (!props.TryGetValue(colName, out var prop) || !prop.CanWrite)
                {
                    continue;
                }

                object val = reader.GetValue(i);
                if (val == DBNull.Value)
                {
                    continue;
                }

                Type targetType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
                object converted = targetType.IsEnum
                    ? Enum.Parse(targetType, val.ToString()!, ignoreCase: true)
                    : Convert.ChangeType(val, targetType);

                prop.SetValue(item, converted);
            }

            result.Add(item);
        }

        return result;
    }

    public int Execute(string sql, params (string Name, object? Value)[] parameters)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        using var cmd = new NpgsqlCommand(sql, conn);
        foreach (var (name, value) in parameters)
        {
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        }

        return cmd.ExecuteNonQuery();
    }
}