namespace HotelManagementSystem.Domain;

public abstract class Person
{
    private string _fullName;
    private string _phoneNumber;

    protected Person(string fullName, string phoneNumber)
    {
        FullName = fullName;
        PhoneNumber = phoneNumber;
    }

    public string FullName
    {
        get => _fullName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Full name is required.");

            _fullName = value.Trim();
        }
    }

    public string PhoneNumber
    {
        get => _phoneNumber;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Phone number is required.");

            _phoneNumber = value.Trim();
        }
    }

    public virtual string GetSummary()
    {
        return $"{FullName} — {PhoneNumber}";
    }
}
