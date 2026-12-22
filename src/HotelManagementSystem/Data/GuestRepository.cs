using HotelManagementSystem.Domain;
using Microsoft.Data.SqlClient;

namespace HotelManagementSystem.Data;

public class GuestRepository
{
    public async Task<List<Guest>> GetAllAsync()
    {
        const string sql = "SELECT GuestId, FullName, PhoneNumber, Email FROM dbo.Guests ORDER BY FullName;";
        List<Guest> guests = new List<Guest>();

        await using SqlConnection connection = DatabaseConnection.Create();
        await connection.OpenAsync();

        await using SqlCommand command = new SqlCommand(sql, connection);
        await using SqlDataReader reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            string email = reader.IsDBNull(3) ? "" : reader.GetString(3);
            Guest guest = new Guest(
                reader.GetString(1),
                reader.GetString(2),
                email,
                reader.GetInt32(0));

            guests.Add(guest);
        }

        return guests;
    }

    public async Task AddAsync(Guest guest)
    {
        const string sql = @"INSERT INTO dbo.Guests (FullName, PhoneNumber, Email)
                             VALUES (@FullName, @PhoneNumber, @Email);";

        await using SqlConnection connection = DatabaseConnection.Create();
        await connection.OpenAsync();

        await using SqlCommand command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@FullName", guest.FullName);
        command.Parameters.AddWithValue("@PhoneNumber", guest.PhoneNumber);
        command.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(guest.Email) ? DBNull.Value : guest.Email);

        await command.ExecuteNonQueryAsync();
    }

    public async Task UpdateAsync(Guest guest)
    {
        const string sql = @"UPDATE dbo.Guests
                             SET FullName = @FullName, PhoneNumber = @PhoneNumber, Email = @Email
                             WHERE GuestId = @GuestId;";

        await using SqlConnection connection = DatabaseConnection.Create();
        await connection.OpenAsync();

        await using SqlCommand command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@GuestId", guest.GuestId);
        command.Parameters.AddWithValue("@FullName", guest.FullName);
        command.Parameters.AddWithValue("@PhoneNumber", guest.PhoneNumber);
        command.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(guest.Email) ? DBNull.Value : guest.Email);

        if (await command.ExecuteNonQueryAsync() == 0)
            throw new InvalidOperationException("The selected guest was not found.");
    }

    public async Task DeleteAsync(int guestId)
    {
        const string sql = "DELETE FROM dbo.Guests WHERE GuestId = @GuestId;";

        await using SqlConnection connection = DatabaseConnection.Create();
        await connection.OpenAsync();

        await using SqlCommand command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@GuestId", guestId);

        if (await command.ExecuteNonQueryAsync() == 0)
            throw new InvalidOperationException("The selected guest was not found.");
    }
}