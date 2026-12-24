namespace HotelManagementSystem;

public partial class BookingsForm : Form
{
    public BookingsForm()
    {
        InitializeComponent();
        LoadChoices();
        RefreshBookings();
    }

    private void LoadChoices()
    {
        guestBox.DataSource = null;
        guestBox.DataSource = HotelData.Guests.ToList();
        guestBox.DisplayMember = "FullName";
        roomBox.DataSource = null;
        roomBox.DataSource = HotelData.Rooms.ToList();
        roomBox.DisplayMember = "Number";
    }

    private void RefreshBookings()
    {
        bookingsGrid.DataSource = null;
        bookingsGrid.DataSource = HotelData.Bookings.Select(b => new
        {
            b.Id,
            b.GuestId,
            b.RoomNumber,
            b.CheckIn,
            b.CheckOut,
            b.Nights,
            TotalPrice = $"{b.TotalPrice:N2} GEL",
            b.Status
        }).ToList();
    }

    private void addButton_Click(object sender, EventArgs e)
    {
        if (guestBox.SelectedItem is not Guest guest || roomBox.SelectedItem is not Room room)
        {
            MessageBox.Show("Add at least one guest and one room first.", "Missing information",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DateTime start = checkInPicker.Value.Date;
        DateTime end = checkOutPicker.Value.Date;
        if (end <= start)
        {
            MessageBox.Show("Check-out must be after check-in.", "Invalid dates",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (!HotelData.IsRoomFree(room.Number, start, end))
        {
            MessageBox.Show("This room is already booked for these dates.", "Room unavailable",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int nights = (end - start).Days;
        HotelData.Bookings.Add(new Booking
        {
            Id = HotelData.NextBookingId(),
            GuestId = guest.Id,
            RoomNumber = room.Number,
            CheckIn = start,
            CheckOut = end,
            TotalPrice = nights * room.PricePerNight
        });
        HotelData.Changed();
        RefreshBookings();
    }

    private void cancelButton_Click(object sender, EventArgs e)
    {
        if (bookingsGrid.CurrentRow == null) return;
        int id = Convert.ToInt32(bookingsGrid.CurrentRow.Cells["Id"].Value);
        var booking = HotelData.Bookings.FirstOrDefault(b => b.Id == id);
        if (booking == null || booking.Status == "Cancelled") return;

        var answer = MessageBox.Show($"Cancel booking #{booking.Id}?", "Confirm cancellation",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes) return;

        booking.Status = "Cancelled";
        HotelData.Changed();
        RefreshBookings();
    }
}