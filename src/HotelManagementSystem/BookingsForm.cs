using System.IO;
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
        checkInButton.Click += CheckInButton_Click;
        checkOutButton.Click += CheckOutButton_Click;
        saveReceiptButton.Click += SaveReceiptButton_Click;
        Load += BookingsForm_Load;

        checkInPicker.MinDate = DateTime.Today;
        checkInPicker.Value = DateTime.Today;
        checkOutPicker.MinDate = DateTime.Today.AddDays(1);
        checkOutPicker.Value = DateTime.Today.AddDays(1);
        checkInPicker.ValueChanged += CheckInPicker_ValueChanged;
    }

    private async void BookingsForm_Load(object? sender, EventArgs e)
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

    private void CheckInPicker_ValueChanged(object? sender, EventArgs e)
    {
        checkOutPicker.MinDate = checkInPicker.Value.Date.AddDays(1);
        if (checkOutPicker.Value.Date <= checkInPicker.Value.Date)
            checkOutPicker.Value = checkOutPicker.MinDate;
    }

    private async void CreateButton_Click(object? sender, EventArgs e)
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


    private async void CancelButton_Click(object? sender, EventArgs e)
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


    private async void CheckInButton_Click(object? sender, EventArgs e)
    {
        if (!TryGetSelectedBooking(out int bookingId, out string status))
            return;

        if (status != "Reserved")
        {
            MessageBox.Show("Only reserved bookings can be checked in.");
            return;
        }

        try
        {
            await _bookingRepository.CheckInAsync(bookingId);
            await LoadBookings();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Could not check in", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private async void CheckOutButton_Click(object? sender, EventArgs e)
    {
        if (!TryGetSelectedBooking(out int bookingId, out string status))
            return;

        if (status != "CheckedIn")
        {
            MessageBox.Show("Only checked-in bookings can be checked out.");
            return;
        }

        try
        {
            await _bookingRepository.CheckOutAsync(bookingId);
            await LoadBookings();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Could not check out", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void SaveReceiptButton_Click(object? sender, EventArgs e)
    {
        if (bookingsGrid.CurrentRow == null)
        {
            MessageBox.Show("Select a booking first.");
            return;
        }

        DataGridViewRow row = bookingsGrid.CurrentRow;
        string receipt =
            "HOTEL BOOKING RECEIPT" + Environment.NewLine +
            "---------------------" + Environment.NewLine +
            "Booking: " + row.Cells["BookingId"].Value + Environment.NewLine +
            "Guest: " + row.Cells["GuestName"].Value + Environment.NewLine +
            "Room: " + row.Cells["RoomNumber"].Value + Environment.NewLine +
            "Room type: " + row.Cells["RoomType"].Value + Environment.NewLine +
            "Check-in: " + Convert.ToDateTime(row.Cells["CheckInDate"].Value).ToShortDateString() + Environment.NewLine +
            "Check-out: " + Convert.ToDateTime(row.Cells["CheckOutDate"].Value).ToShortDateString() + Environment.NewLine +
            "Nights: " + row.Cells["NumberOfNights"].Value + Environment.NewLine +
            "Total: " + Convert.ToDecimal(row.Cells["TotalAmount"].Value).ToString("N2") + " GEL" + Environment.NewLine +
            "Status: " + row.Cells["Status"].Value + Environment.NewLine;

        using SaveFileDialog dialog = new SaveFileDialog();
        dialog.Title = "Save booking receipt";
        dialog.Filter = "Text files (*.txt)|*.txt";
        dialog.FileName = "Booking-" + row.Cells["BookingId"].Value + ".txt";

        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            File.WriteAllText(dialog.FileName, receipt);
            MessageBox.Show("Receipt saved successfully.", "Hotel Management");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Could not save receipt", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private bool TryGetSelectedBooking(out int bookingId, out string status)
    {
        bookingId = 0;
        status = "";

        if (bookingsGrid.CurrentRow == null)
        {
            MessageBox.Show("Select a booking first.");
            return false;
        }

        bookingId = Convert.ToInt32(bookingsGrid.CurrentRow.Cells["BookingId"].Value);
        status = Convert.ToString(bookingsGrid.CurrentRow.Cells["Status"].Value) ?? "";
        return true;
    }
}