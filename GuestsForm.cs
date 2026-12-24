namespace HotelManagementSystem;

public partial class GuestsForm : Form
{
    public GuestsForm()
    {
        InitializeComponent();
        RefreshGuests();
    }

    private void RefreshGuests()
    {
        guestsGrid.DataSource = null;
        guestsGrid.DataSource = HotelData.Guests.ToList();
    }

    private void addButton_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(nameBox.Text) || string.IsNullOrWhiteSpace(phoneBox.Text))
        {
            MessageBox.Show("Enter the guest name and phone number.", "Check the details",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        HotelData.Guests.Add(new Guest(HotelData.NextGuestId(), nameBox.Text.Trim(), phoneBox.Text.Trim()));
        HotelData.Changed();
        RefreshGuests();
        nameBox.Clear();
        phoneBox.Clear();
        nameBox.Focus();
    }

    private void deleteButton_Click(object sender, EventArgs e)
    {
        if (guestsGrid.CurrentRow?.DataBoundItem is not Guest selected) return;
        if (HotelData.Bookings.Any(b => b.GuestId == selected.Id && b.Status != "Cancelled"))
        {
            MessageBox.Show("This guest has a booking and cannot be deleted.", "Guest in use",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var answer = MessageBox.Show($"Delete guest {selected.FullName}?", "Confirm deletion",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes) return;

        HotelData.Guests.RemoveAll(g => g.Id == selected.Id);
        HotelData.Changed();
        RefreshGuests();
    }
}