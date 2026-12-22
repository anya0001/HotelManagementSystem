using HotelManagementSystem.Domain;
using Microsoft.Data.SqlClient;

namespace HotelManagementSystem.Data;

public class RoomRepository
{
    public async Task<List<Room>> GetAllAsync()
    {
        const string sql = """
            SELECT RoomNumber, RoomType, PricePerNight, Capacity, IsActive
            FROM dbo.Rooms
            ORDER BY RoomNumber;
            """;

        var rooms = new List<Room>();

        await using var connection = DatabaseConnection.Create();
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            var type = Enum.Parse<RoomType>(reader.GetString(1), ignoreCase: true);
            var room = new Room(
                int.Parse(reader.GetString(0)),
                type,
                reader.GetDecimal(2),
                reader.GetInt32(3))
            {
                IsActive = reader.GetBoolean(4)
            };

            rooms.Add(room);
        }

        return rooms;
    }

    public async Task AddAsync(Room room)
    {
        const string sql = """
            INSERT INTO dbo.Rooms (RoomNumber, RoomType, PricePerNight, Capacity, IsActive)
            VALUES (@RoomNumber, @RoomType, @PricePerNight, @Capacity, @IsActive);
            """;

        await using var connection = DatabaseConnection.Create();
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@RoomNumber", room.RoomNumber.ToString());
        command.Parameters.AddWithValue("@RoomType", room.Type.ToString());
        command.Parameters.AddWithValue("@PricePerNight", room.PricePerNight);
        command.Parameters.AddWithValue("@Capacity", room.Capacity);
        command.Parameters.AddWithValue("@IsActive", room.IsActive);

        await command.ExecuteNonQueryAsync();
    }

    public async Task UpdateAsync(int originalRoomNumber, Room room)
    {
        const string sql = """
            UPDATE dbo.Rooms
            SET RoomNumber = @RoomNumber,
                RoomType = @RoomType,
                PricePerNight = @PricePerNight,
                Capacity = @Capacity,
                IsActive = @IsActive
            WHERE RoomNumber = @OriginalRoomNumber;
            """;

        await using var connection = DatabaseConnection.Create();
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@RoomNumber", room.RoomNumber.ToString());
        command.Parameters.AddWithValue("@RoomType", room.Type.ToString());
        command.Parameters.AddWithValue("@PricePerNight", room.PricePerNight);
        command.Parameters.AddWithValue("@Capacity", room.Capacity);
        command.Parameters.AddWithValue("@IsActive", room.IsActive);
        command.Parameters.AddWithValue("@OriginalRoomNumber", originalRoomNumber.ToString());

        if (await command.ExecuteNonQueryAsync() == 0)
            throw new InvalidOperationException("The selected room was not found.");
    }

    public async Task DeleteAsync(int roomNumber)
    {
        const string sql = "DELETE FROM dbo.Rooms WHERE RoomNumber = @RoomNumber;";

        await using var connection = DatabaseConnection.Create();
        await connection.OpenAsync();

        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@RoomNumber", roomNumber.ToString());

        if (await command.ExecuteNonQueryAsync() == 0)
            throw new InvalidOperationException("The selected room was not found.");
    }
}
