using Microsoft.Data.SqlClient;

namespace HotelManagementSystem.Data;

public static class DatabaseConnection
{
    private const string ConnectionString =
        @"Server=(localdb)\MSSQLLocalDB;Database=HotelManagementDb;Integrated Security=True;TrustServerCertificate=True;";

    public static SqlConnection Create()
    {
        return new SqlConnection(ConnectionString);
    }

    public static SqlConnection CreateMaster()
    {
        var builder = new SqlConnectionStringBuilder(ConnectionString)
        {
            InitialCatalog = "master"
        };

        return new SqlConnection(builder.ConnectionString);
    }
}
