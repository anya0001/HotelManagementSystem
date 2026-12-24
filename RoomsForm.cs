namespace HotelManagementSystem;

public partial class RoomsForm : Form
{
    public RoomsForm()
    {
        InitializeComponent();
        RefreshRooms();
    }

    private void RefreshRooms()
    {
        roomsGrid.DataSource = null;
        roomsGrid.DataSource = HotelData.Rooms.ToList();
    }

    private void addButton_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(numberBox.Text, out int number) ||
            !decimal.TryParse(priceBox.Text, out decimal price) || price <= 0 ||
            string.IsNullOrWhiteSpace(typeBox.Text))
        {
            MessageBox.Show("Enter a valid room number, type and price.", "Check the details",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (HotelData.Rooms.Any(r => r.Number == number))
        {
            MessageBox.Show("This room number already exists.", "Duplicate room",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        HotelData.Rooms.Add(new Room(number, typeBox.Text.Trim(), price));
        HotelData.Changed();
        RefreshRooms();
        numberBox.Clear();
        typeBox.Clear();
        priceBox.Clear();
        numberBox.Focus();
    }

    private void deleteButton_Click(object sender, EventArgs e)
    {
        if (roomsGrid.CurrentRow?.DataBoundItem is not Room selected) return;
        if (HotelData.Bookings.Any(b => b.RoomNumber == selected.Number && b.Status != "Cancelled"))
        {
            MessageBox.Show("This room has a booking and cannot be deleted.", "Room in use",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var answer = MessageBox.Show($"Delete room {selected.Number}?", "Confirm deletion",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes) return;

        HotelData.Rooms.RemoveAll(r => r.Number == selected.Number);
        HotelData.Changed();
        RefreshRooms();
    }
}