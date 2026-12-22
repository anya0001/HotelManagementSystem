using Microsoft.Data.SqlClient;

namespace HotelManagementSystem.Data;

public static class DatabaseConnection
{
    // LocalDB uses the current Windows account, so no username or password is needed.
    private const string ConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=HotelManagementDb;Integrated Security=True;TrustServerCertificate=True;";

    public static SqlConnection Create()
    {
        return new SqlConnection(ConnectionString);
    }

    public static async Task<bool> CanConnectAsync()
    {
        try
        {
            await using var connection = Create();
            await connection.OpenAsync();
            return true;
        }
        catch (SqlException)
        {
            return false;
        }
    }
}
