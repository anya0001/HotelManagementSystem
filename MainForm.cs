namespace HotelManagementSystem;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
        UpdateSummary();
        HotelData.DataChanged += UpdateSummary;
    }

    private void UpdateSummary()
    {
        roomsLabel.Text = HotelData.Rooms.Count.ToString();
        guestsLabel.Text = HotelData.Guests.Count.ToString();
        bookingsLabel.Text = HotelData.Bookings.Count.ToString();
    }

    private void roomsButton_Click(object sender, EventArgs e)
    {
        using var form = new RoomsForm();
        form.ShowDialog();
        UpdateSummary();
    }

    private void guestsButton_Click(object sender, EventArgs e)
    {
        using var form = new GuestsForm();
        form.ShowDialog();
        UpdateSummary();
    }

    private void bookingsButton_Click(object sender, EventArgs e)
    {
        using var form = new BookingsForm();
        form.ShowDialog();
        UpdateSummary();
    }
}