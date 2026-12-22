using System.Data;
using HotelManagementSystem.Domain;
using Microsoft.Data.SqlClient;

namespace HotelManagementSystem.Data;

public class RoomChoice
{
    public int RoomId { get; set; }
    public int RoomNumber { get; set; }

    public override string ToString()
    {
        return RoomNumber.ToString();
    }
}

public class BookingRepository
{
    public async Task<List<RoomChoice>> GetActiveRoomsAsync()
    {
        const string sql = "SELECT RoomId, RoomNumber FROM dbo.Rooms WHERE IsActive = 1 ORDER BY RoomNumber;";
        List<RoomChoice> rooms = new List<RoomChoice>();

        await using SqlConnection connection = DatabaseConnection.Create();
        await connection.OpenAsync();
        await using SqlCommand command = new SqlCommand(sql, connection);
        await using SqlDataReader reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            rooms.Add(new RoomChoice
            {
                RoomId = reader.GetInt32(0),
                RoomNumber = int.Parse(reader.GetString(1))
            });
        }

        return rooms;
    }

    public async Task<DataTable> GetAllAsync()
    {
        const string sql = @"SELECT BookingId, GuestName, RoomNumber, RoomType,
                                    CheckInDate, CheckOutDate, NumberOfNights,
                                    TotalAmount, Status
                             FROM dbo.v_BookingSummary
                             ORDER BY BookingId DESC;";

        DataTable table = new DataTable();

        await using SqlConnection connection = DatabaseConnection.Create();
        await connection.OpenAsync();
        await using SqlCommand command = new SqlCommand(sql, connection);
        await using SqlDataReader reader = await command.ExecuteReaderAsync();

        table.Load(reader);
        return table;
    }

    public async Task CreateAsync(int guestId, int roomId, DateTime checkIn, DateTime checkOut)
    {
        await using SqlConnection connection = DatabaseConnection.Create();
        await connection.OpenAsync();

        await using SqlCommand command = new SqlCommand("dbo.usp_CreateBooking", connection);
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@GuestId", guestId);
        command.Parameters.AddWithValue("@RoomId", roomId);
        command.Parameters.AddWithValue("@CheckInDate", checkIn.Date);
        command.Parameters.AddWithValue("@CheckOutDate", checkOut.Date);

        await command.ExecuteNonQueryAsync();
    }

    public async Task CancelAsync(int bookingId)
    {
        await UpdateStatusAsync(bookingId, "Reserved", "Cancelled",
            "Only reserved bookings can be cancelled.");
    }

    public async Task CheckInAsync(int bookingId)
    {
        await UpdateStatusAsync(bookingId, "Reserved", "CheckedIn",
            "Only reserved bookings can be checked in.");
    }

    public async Task CheckOutAsync(int bookingId)
    {
        await UpdateStatusAsync(bookingId, "CheckedIn", "CheckedOut",
            "Only checked-in bookings can be checked out.");
    }

    private async Task UpdateStatusAsync(
        int bookingId, string currentStatus, string newStatus, string errorMessage)
    {
        const string sql = @"UPDATE dbo.Bookings
                             SET Status = @NewStatus
                             WHERE BookingId = @BookingId AND Status = @CurrentStatus;";

        await using SqlConnection connection = DatabaseConnection.Create();
        await connection.OpenAsync();
        await using SqlCommand command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@BookingId", bookingId);
        command.Parameters.AddWithValue("@CurrentStatus", currentStatus);
        command.Parameters.AddWithValue("@NewStatus", newStatus);

        if (await command.ExecuteNonQueryAsync() == 0)
            throw new InvalidOperationException(errorMessage);
    }
}