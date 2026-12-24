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

        if (roomsGrid.Columns["Number"] != null)
            roomsGrid.Columns["Number"].HeaderText = "Room";
        if (roomsGrid.Columns["Type"] != null)
            roomsGrid.Columns["Type"].HeaderText = "Room type";
        if (roomsGrid.Columns["PricePerNight"] != null)
        {
            roomsGrid.Columns["PricePerNight"].HeaderText = "Price per night (GEL)";
            roomsGrid.Columns["PricePerNight"].DefaultCellStyle.Format = "N2";
        }
        if (roomsGrid.Columns["IsAvailable"] != null)
            roomsGrid.Columns["IsAvailable"].HeaderText = "Available";
    }

    private void addButton_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(numberBox.Text, out int number) ||
            !decimal.TryParse(priceBox.Text, out decimal price) || price <= 0 ||
            string.IsNullOrWhiteSpace(typeBox.Text))
        {
            MessageBox.Show("Enter a valid room number, room type and nightly price.",
                "Check the room details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (HotelData.Rooms.Any(r => r.Number == number))
        {
            MessageBox.Show("A room with this number already exists.",
                "Room already exists", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            numberBox.Focus();
            return;
        }

        HotelData.Rooms.Add(new Room(number, typeBox.Text.Trim(), price));
        HotelData.Changed();
        RefreshRooms();
        numberBox.Clear();
        typeBox.Text = "";
        priceBox.Clear();
        numberBox.Focus();
    }

    private void deleteButton_Click(object sender, EventArgs e)
    {
        if (roomsGrid.CurrentRow?.DataBoundItem is not Room selected)
        {
            MessageBox.Show("Select a room from the table first.",
                "No room selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (HotelData.Bookings.Any(b => b.RoomNumber == selected.Number && b.Status != "Cancelled"))
        {
            MessageBox.Show("This room has a booking and cannot be deleted.",
                "Room in use", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var answer = MessageBox.Show($"Delete room {selected.Number}?",
            "Confirm deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes) return;

        HotelData.Rooms.RemoveAll(r => r.Number == selected.Number);
        HotelData.Changed();
        RefreshRooms();
    }
}