namespace HotelManagementSystem.Domain;

public class Room
{
    private int _roomNumber;
    private decimal _pricePerNight;
    private int _capacity;

    public Room(int roomNumber, RoomType type, decimal pricePerNight, int capacity)
    {
        RoomNumber = roomNumber;
        Type = type;
        PricePerNight = pricePerNight;
        Capacity = capacity;
        IsActive = true;
    }

    public int RoomNumber
    {
        get => _roomNumber;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Room number must be positive.");

            _roomNumber = value;
        }
    }

    public RoomType Type { get; set; }

    public decimal PricePerNight
    {
        get => _pricePerNight;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Price cannot be negative.");

            _pricePerNight = value;
        }
    }

    public int Capacity
    {
        get => _capacity;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(value), "Capacity must be at least one.");

            _capacity = value;
        }
    }

    public bool IsActive { get; set; }

    public override string ToString()
    {
        return $"Room {RoomNumber} — {Type} — {PricePerNight:C} per night";
    }
}
