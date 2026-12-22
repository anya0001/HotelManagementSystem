namespace HotelManagementSystem.Domain;

public sealed class Guest : Person
{
    public Guest(string fullName, string phoneNumber, string email)
        : base(fullName, phoneNumber)
    {
        Email = email;
    }

    public string Email { get; set; }

    public override string GetSummary()
    {
        return $"{base.GetSummary()} — {Email}";
    }
}
