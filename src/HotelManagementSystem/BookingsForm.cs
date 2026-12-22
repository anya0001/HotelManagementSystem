using HotelManagementSystem.Data;
using HotelManagementSystem.Domain;

namespace HotelManagementSystem;

public partial class BookingsForm : Form
{
    private readonly BookingRepository _bookingRepository = new BookingRepository();
    private readonly GuestRepository _guestRepository = new GuestRepository();

    public BookingsForm()
    {
        InitializeComponent();
        createButton.Click += CreateButton_Click;
        cancelButton.Click += CancelButton_Click;
        exportButton.Click += ExportButton_Click;
        Load += BookingsForm_Load;

        checkInPicker.MinDate = DateTime.Today;
        checkInPicker.Value = DateTime.Today;
        checkOutPicker.MinDate = DateTime.Today.AddDays(1);
        checkOutPicker.Value = DateTime.Today.AddDays(1);
        checkInPicker.ValueChanged += CheckInPicker_ValueChanged;
    }

    private async void BookingsForm_Load(object sender, EventArgs e)
    {
        await LoadOptions();
        await LoadBookings();
    }

    private async Task LoadOptions()
    {
        try
        {
            guestBox.DataSource = await _guestRepository.GetAllAsync();
            guestBox.DisplayMember = "FullName";
            guestBox.ValueMember = "GuestId";

            roomBox.DataSource = await _bookingRepository.GetActiveRoomsAsync();
            roomBox.DisplayMember = "RoomNumber";
            roomBox.ValueMember = "RoomId";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Could not load booking options", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task LoadBookings()
    {
        try
        {
            bookingsGrid.DataSource = await _bookingRepository.GetAllAsync();
            bookingsGrid.Columns["BookingId"].HeaderText = "Booking";
            bookingsGrid.Columns["GuestName"].HeaderText = "Guest";
            bookingsGrid.Columns["RoomNumber"].HeaderText = "Room";
            bookingsGrid.Columns["RoomType"].HeaderText = "Type";
            bookingsGrid.Columns["CheckInDate"].HeaderText = "Check-in";
            bookingsGrid.Columns["CheckOutDate"].HeaderText = "Check-out";
            bookingsGrid.Columns["NumberOfNights"].HeaderText = "Nights";
            bookingsGrid.Columns["TotalAmount"].HeaderText = "Total (GEL)";
            bookingsGrid.Columns["TotalAmount"].DefaultCellStyle.Format = "N2";
            bookingsGrid.Columns["Status"].HeaderText = "Status";
            statusLabel.Text = "Bookings: " + bookingsGrid.Rows.Count;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Could not load bookings", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void CheckInPicker_ValueChanged(object sender, EventArgs e)
    {
        checkOutPicker.MinDate = checkInPicker.Value.Date.AddDays(1);
        if (checkOutPicker.Value.Date <= checkInPicker.Value.Date)
            checkOutPicker.Value = checkOutPicker.MinDate;
    }

    private async void CreateButton_Click(object sender, EventArgs e)
    {
        if (guestBox.SelectedItem is not Guest guest ||
            roomBox.SelectedItem is not RoomChoice room)
        {
            MessageBox.Show("Add at least one guest and make sure an active room exists.");
            return;
        }

        if (checkOutPicker.Value.Date <= checkInPicker.Value.Date)
        {
            MessageBox.Show("Check-out must be later than check-in.");
            return;
        }

        try
        {
            await _bookingRepository.CreateAsync(
                guest.GuestId,
                room.RoomId,
                checkInPicker.Value,
                checkOutPicker.Value);

            MessageBox.Show("Booking created successfully.", "Hotel Management");
            await LoadBookings();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Could not create booking", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }


    private void ExportButton_Click(object sender, EventArgs e)
    {
        if (bookingsGrid.Rows.Count == 0)
        {
            MessageBox.Show("There are no bookings to export.");
            return;
        }

        using SaveFileDialog dialog = new SaveFileDialog();
        dialog.Filter = "CSV file (*.csv)|*.csv";
        dialog.FileName = "Bookings.csv";

        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            using StreamWriter writer = new StreamWriter(dialog.FileName);

            List<string> headers = new List<string>();
            foreach (DataGridViewColumn column in bookingsGrid.Columns)
                headers.Add(CsvValue(column.HeaderText));

            writer.WriteLine(string.Join(",", headers));

            foreach (DataGridViewRow row in bookingsGrid.Rows)
            {
                List<string> values = new List<string>();
                foreach (DataGridViewCell cell in row.Cells)
                    values.Add(CsvValue(cell.Value));

                writer.WriteLine(string.Join(",", values));
            }

            MessageBox.Show("Bookings exported successfully.");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Export failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private string CsvValue(object? value)
    {
        string text = Convert.ToString(value) ?? "";
        return "\"" + text.Replace("\"", "\"\"") + "\"";
    }

    private async void CancelButton_Click(object sender, EventArgs e)
    {
        if (bookingsGrid.CurrentRow == null)
        {
            MessageBox.Show("Select a booking first.");
            return;
        }

        int bookingId = Convert.ToInt32(bookingsGrid.CurrentRow.Cells["BookingId"].Value);
        string status = Convert.ToString(bookingsGrid.CurrentRow.Cells["Status"].Value) ?? "";

        if (status != "Reserved")
        {
            MessageBox.Show("Only reserved bookings can be cancelled.");
            return;
        }

        DialogResult answer = MessageBox.Show(
            "Cancel the selected booking?",
            "Confirm cancellation",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (answer != DialogResult.Yes)
            return;

        try
        {
            await _bookingRepository.CancelAsync(bookingId);
            await LoadBookings();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Could not cancel booking", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}