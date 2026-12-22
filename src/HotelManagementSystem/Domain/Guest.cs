namespace HotelManagementSystem.Domain;

public sealed class Guest : Person
{
    public Guest(string fullName, string phoneNumber, string email, int guestId = 0)
        : base(fullName, phoneNumber)
    {
        GuestId = guestId;
        Email = email;
    }

    public int GuestId { get; set; }
    public string Email { get; set; }

    public override string GetSummary()
    {
        return $"{base.GetSummary()} — {Email}";
    }
}