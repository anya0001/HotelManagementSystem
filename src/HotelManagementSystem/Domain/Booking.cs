namespace HotelManagementSystem.Domain;

public class Booking
{
    public Booking(int bookingId, Guest guest, Room room, DateTime checkIn, DateTime checkOut)
    {
        if (checkOut.Date <= checkIn.Date)
            throw new ArgumentException("Check-out must be later than check-in.");

        BookingId = bookingId;
        Guest = guest ?? throw new ArgumentNullException(nameof(guest));
        Room = room ?? throw new ArgumentNullException(nameof(room));
        CheckIn = checkIn.Date;
        CheckOut = checkOut.Date;
        Status = BookingStatus.Reserved;
    }

    public int BookingId { get; }
    public Guest Guest { get; }
    public Room Room { get; }
    public DateTime CheckIn { get; }
    public DateTime CheckOut { get; }
    public BookingStatus Status { get; private set; }

    public int NumberOfNights => (CheckOut - CheckIn).Days;

    public decimal CalculateTotal()
    {
        return NumberOfNights * Room.PricePerNight;
    }

    public void ChangeStatus(BookingStatus newStatus)
    {
        if (Status == BookingStatus.Cancelled || Status == BookingStatus.CheckedOut)
            throw new InvalidOperationException("A completed or cancelled booking cannot be changed.");

        Status = newStatus;
    }
}
