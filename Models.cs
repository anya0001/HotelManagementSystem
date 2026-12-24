using System.Text.Json;

namespace HotelManagementSystem;

public class Room
{
    public int Number { get; set; }
    public string Type { get; set; } = "Standard";
    public decimal PricePerNight { get; set; }
    public bool IsAvailable { get; set; } = true;

    public Room() { }
    public Room(int number, string type, decimal price)
    {
        Number = number;
        Type = type;
        PricePerNight = price;
    }

    public virtual string GetDescription() => $"Room {Number} - {Type}";
}

public class Person
{
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";

    public Person() { }
    public Person(string name, string phone)
    {
        FullName = name;
        Phone = phone;
    }

    public virtual string GetInfo() => FullName;
}

public class Guest : Person
{
    public int Id { get; set; }

    public Guest() { }
    public Guest(int id, string name, string phone) : base(name, phone)
    {
        Id = id;
    }

    public override string GetInfo() => $"Guest #{Id}: {FullName}";
}

public class Booking
{
    public int Id { get; set; }
    public int RoomNumber { get; set; }
    public int GuestId { get; set; }
    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }
    public decimal TotalPrice { get; set; }
    public string Status { get; set; } = "Reserved";

    public int Nights => (CheckOut.Date - CheckIn.Date).Days;
}

public static class HotelData
{
    private static readonly string FilePath =
        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "hotelData.json");

    public static List<Room> Rooms { get; private set; } = new();
    public static List<Guest> Guests { get; private set; } = new();
    public static List<Booking> Bookings { get; private set; } = new();

    public static event Action? DataChanged;

    public static int NextGuestId() => Guests.Count == 0 ? 1 : Guests.Max(g => g.Id) + 1;
    public static int NextBookingId() => Bookings.Count == 0 ? 1 : Bookings.Max(b => b.Id) + 1;

    public static void Load()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                var saved = JsonSerializer.Deserialize<HotelSave>(File.ReadAllText(FilePath));
                if (saved != null)
                {
                    Rooms = saved.Rooms ?? new List<Room>();
                    Guests = saved.Guests ?? new List<Guest>();
                    Bookings = saved.Bookings ?? new List<Booking>();
                }
            }

            if (Rooms.Count == 0)
            {
                Rooms = new List<Room>
                {
                    new(101, "Single", 80),
                    new(102, "Double", 120),
                    new(201, "Family", 180)
                };
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Could not load saved data: " + ex.Message);
        }
    }

    public static void Save()
    {
        try
        {
            var saved = new HotelSave { Rooms = Rooms, Guests = Guests, Bookings = Bookings };
            File.WriteAllText(FilePath, JsonSerializer.Serialize(saved, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception ex)
        {
            MessageBox.Show("Could not save data: " + ex.Message);
        }
    }

    public static void Changed()
    {
        Save();
        DataChanged?.Invoke();
    }

    public static bool IsRoomFree(int roomNumber, DateTime from, DateTime to)
    {
        return !Bookings.Any(b => b.RoomNumber == roomNumber &&
            b.Status != "Cancelled" && from.Date < b.CheckOut.Date && to.Date > b.CheckIn.Date);
    }

    private class HotelSave
    {
        public List<Room>? Rooms { get; set; }
        public List<Guest>? Guests { get; set; }
        public List<Booking>? Bookings { get; set; }
    }
}
