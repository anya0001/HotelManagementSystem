using HotelManagementSystem.Data;
using HotelManagementSystem.Domain;

namespace HotelManagementSystem;

public partial class MainForm : Form
{
    private readonly RoomRepository _roomRepository = new RoomRepository();
    private readonly BindingSource _roomsSource = new BindingSource();
    private List<Room> _rooms = new List<Room>();

    public MainForm()
    {
        InitializeComponent();
        _roomsSource.DataSource = _rooms;
        roomsGrid.DataSource = _roomsSource;

        addButton.Click += AddRoom_Click;
        editButton.Click += EditRoom_Click;
        deleteButton.Click += DeleteRoom_Click;
        refreshButton.Click += RefreshButton_Click;
        guestsButton.Click += GuestsButton_Click;
        searchBox.TextChanged += SearchBox_TextChanged;
        roomsGrid.SelectionChanged += RoomsGrid_SelectionChanged;
        roomsGrid.CellDoubleClick += RoomsGrid_CellDoubleClick;

        UpdateSelectionButtons();
    }

    private void GuestsButton_Click(object? sender, EventArgs e)
    {
        using GuestsForm form = new GuestsForm();
        form.ShowDialog(this);
    }

    private void BookingsButton_Click(object? sender, EventArgs e)
    {
        using BookingsForm form = new BookingsForm();
        form.ShowDialog(this);
    }

    private async void MainForm_Shown(object? sender, EventArgs e)
    {
        await LoadRooms();
    }

    private async void RefreshButton_Click(object? sender, EventArgs e)
    {
        await LoadRooms();
    }

    private async Task LoadRooms()
    {
        try
        {
            _rooms = await _roomRepository.GetAllAsync();
            ApplyRoomFilter();
            statusLabel.Text = "Connected | " + _rooms.Count + " room(s)";
        }
        catch (Exception ex)
        {
            statusLabel.Text = "Database connection failed.";
            MessageBox.Show(
                "Could not load rooms from the local database.\n\n" + ex.Message,
                "Database error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void ApplyRoomFilter()
    {
        string searchText = searchBox.Text.Trim();
        List<Room> filteredRooms = new List<Room>();

        foreach (Room room in _rooms)
        {
            if (room.RoomNumber.ToString().Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                room.Type.ToString().Contains(searchText, StringComparison.OrdinalIgnoreCase))
            {
                filteredRooms.Add(room);
            }
        }

        _roomsSource.DataSource = filteredRooms;
        _roomsSource.ResetBindings(false);
        UpdateSelectionButtons();
    }

    private void SearchBox_TextChanged(object? sender, EventArgs e)
    {
        ApplyRoomFilter();
    }

    private void RoomsGrid_SelectionChanged(object? sender, EventArgs e)
    {
        UpdateSelectionButtons();
    }

    private void RoomsGrid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
            EditRoom_Click(sender, e);
    }

    private Room? SelectedRoom
    {
        get
        {
            if (roomsGrid.CurrentRow == null)
                return null;

            return roomsGrid.CurrentRow.DataBoundItem as Room;
        }
    }

    private void UpdateSelectionButtons()
    {
        bool hasSelection = SelectedRoom != null;
        editButton.Enabled = hasSelection;
        deleteButton.Enabled = hasSelection;
    }

    private async void AddRoom_Click(object? sender, EventArgs e)
    {
        using (RoomDialog dialog = new RoomDialog())
        {
            if (dialog.ShowDialog(this) != DialogResult.OK || dialog.Result == null)
                return;

            try
            {
                await _roomRepository.AddAsync(dialog.Result);
                await LoadRooms();
            }
            catch (Exception ex)
            {
                ShowOperationError(ex);
            }
        }
    }

    private async void EditRoom_Click(object? sender, EventArgs e)
    {
        Room? selected = SelectedRoom;
        if (selected == null)
            return;

        using (RoomDialog dialog = new RoomDialog(selected))
        {
            if (dialog.ShowDialog(this) != DialogResult.OK || dialog.Result == null)
                return;

            try
            {
                await _roomRepository.UpdateAsync(selected.RoomNumber, dialog.Result);
                await LoadRooms();
            }
            catch (Exception ex)
            {
                ShowOperationError(ex);
            }
        }
    }

    private async void DeleteRoom_Click(object? sender, EventArgs e)
    {
        Room? selected = SelectedRoom;
        if (selected == null)
            return;

        DialogResult answer = MessageBox.Show(
            "Delete room " + selected.RoomNumber + "?",
            "Confirm deletion",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (answer != DialogResult.Yes)
            return;

        try
        {
            await _roomRepository.DeleteAsync(selected.RoomNumber);
            await LoadRooms();
        }
        catch (Exception ex)
        {
            ShowOperationError(ex);
        }
    }

    private void ShowOperationError(Exception ex)
    {
        MessageBox.Show(ex.Message, "Operation failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}