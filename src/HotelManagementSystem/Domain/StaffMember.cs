namespace HotelManagementSystem.Domain;

public sealed class StaffMember : Person
{
    public StaffMember(string fullName, string phoneNumber, string position)
        : base(fullName, phoneNumber)
    {
        Position = position;
    }

    public string Position { get; set; }

    public override string GetSummary()
    {
        return $"{base.GetSummary()} — {Position}";
    }
}
