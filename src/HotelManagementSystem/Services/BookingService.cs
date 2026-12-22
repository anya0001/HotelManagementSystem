using HotelManagementSystem.Domain;

namespace HotelManagementSystem.Services;

public class BookingService
{
    private readonly List<Booking> _bookings = new();

    public IReadOnlyList<Booking> Bookings => _bookings.AsReadOnly();

    public bool IsRoomAvailable(Room room, DateTime checkIn, DateTime checkOut)
    {
        if (checkOut.Date <= checkIn.Date)
            throw new ArgumentException("Check-out must be later than check-in.");

        return !_bookings.Any(booking =>
            booking.Room.RoomNumber == room.RoomNumber &&
            booking.Status != BookingStatus.Cancelled &&
            booking.Status != BookingStatus.CheckedOut &&
            checkIn.Date < booking.CheckOut &&
            checkOut.Date > booking.CheckIn);
    }

    public Booking CreateBooking(
        int bookingId,
        Guest guest,
        Room room,
        DateTime checkIn,
        DateTime checkOut)
    {
        if (!IsRoomAvailable(room, checkIn, checkOut))
            throw new InvalidOperationException("The selected room is not available for these dates.");

        var booking = new Booking(bookingId, guest, room, checkIn, checkOut);
        _bookings.Add(booking);
        return booking;
    }

    public decimal CalculateTotal(Room room, int numberOfNights)
    {
        if (numberOfNights <= 0)
            throw new ArgumentOutOfRangeException(nameof(numberOfNights));

        return room.PricePerNight * numberOfNights;
    }

    public decimal CalculateTotal(Booking booking)
    {
        ArgumentNullException.ThrowIfNull(booking);
        return booking.CalculateTotal();
    }
}
