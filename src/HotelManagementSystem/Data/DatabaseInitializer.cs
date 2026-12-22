using System.Reflection;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace HotelManagementSystem.Data;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync()
    {
        await using var connection = DatabaseConnection.CreateMaster();
        await connection.OpenAsync();

        const string checkSql = "SELECT DB_ID(N'HotelManagementDb');";
        await using var checkCommand = new SqlCommand(checkSql, connection);
        var databaseId = await checkCommand.ExecuteScalarAsync();

        if (databaseId is not null && databaseId != DBNull.Value)
            return;

        await using var stream = Assembly.GetExecutingAssembly()
            .GetManifestResourceStream("HotelManagementSystem.Database.01_CreateSchema.sql")
            ?? throw new InvalidOperationException("The database setup script was not found.");

        using var reader = new StreamReader(stream);
        var script = await reader.ReadToEndAsync();

        var batches = Regex.Split(script, @"(?im)^\s*GO\s*(?:--.*)?$")
            .Where(batch => !string.IsNullOrWhiteSpace(batch));

        foreach (var batch in batches)
        {
            await using var command = new SqlCommand(batch, connection);
            await command.ExecuteNonQueryAsync();
        }
    }
}
