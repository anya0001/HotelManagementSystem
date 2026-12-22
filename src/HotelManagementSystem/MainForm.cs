using HotelManagementSystem.Data;
using HotelManagementSystem.Domain;

namespace HotelManagementSystem;

public class MainForm : Form
{
    private readonly RoomRepository _roomRepository = new();
    private readonly DataGridView _roomsGrid = new();
    private readonly BindingSource _roomsSource = new();
    private readonly Label _statusLabel = new();
    private readonly TextBox _searchBox = new();
    private readonly Button _editButton;
    private readonly Button _deleteButton;
    private List<Room> _rooms = new();

    public MainForm()
    {
        Text = "Hotel Management System";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(900, 560);
        Size = new Size(1100, 700);
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 10);

        BuildInterface();
        Shown += async (_, _) => await LoadRoomsAsync();
    }

    private void BuildInterface()
    {
        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 100,
            BackColor = Color.FromArgb(31, 52, 78),
            Padding = new Padding(24, 16, 24, 12)
        };

        header.Controls.Add(new Label
        {
            Text = "HOTEL MANAGEMENT",
            ForeColor = Color.White,
            Font = new Font("Segoe UI Semibold", 19, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(24, 15)
        });
        header.Controls.Add(new Label
        {
            Text = "Rooms management",
            ForeColor = Color.FromArgb(210, 220, 232),
            AutoSize = true,
            Location = new Point(26, 55)
        });

        var toolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 62,
            Padding = new Padding(20, 12, 20, 8),
            BackColor = Color.White,
            WrapContents = false
        };

        toolbar.Controls.Add(CreateButton("Add room", AddRoom_Click, Color.FromArgb(41, 112, 82)));
        _editButton = CreateButton("Edit selected", EditRoom_Click);
        _deleteButton = CreateButton("Delete selected", DeleteRoom_Click, Color.FromArgb(166, 65, 65));
        toolbar.Controls.Add(_editButton);
        toolbar.Controls.Add(_deleteButton);
        toolbar.Controls.Add(CreateButton("Refresh", async (_, _) => await LoadRoomsAsync()));

        var searchPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 58,
            Padding = new Padding(20, 10, 20, 8),
            BackColor = Color.FromArgb(245, 247, 250)
        };
        searchPanel.Controls.Add(new Label
        {
            Text = "Search rooms",
            AutoSize = true,
            Location = new Point(20, 17),
            ForeColor = Color.FromArgb(55, 65, 81)
        });
        _searchBox.Location = new Point(135, 11);
        _searchBox.Width = 300;
        _searchBox.PlaceholderText = "Room number or room type...";
        _searchBox.BorderStyle = BorderStyle.FixedSingle;
        _searchBox.TextChanged += (_, _) => ApplyRoomFilter();
        searchPanel.Controls.Add(_searchBox);

        _roomsGrid.Dock = DockStyle.Fill;
        _roomsGrid.AutoGenerateColumns = false;
        _roomsGrid.AllowUserToAddRows = false;
        _roomsGrid.AllowUserToDeleteRows = false;
        _roomsGrid.ReadOnly = true;
        _roomsGrid.RowHeadersVisible = false;
        _roomsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _roomsGrid.MultiSelect = false;
        _roomsGrid.BackgroundColor = Color.White;
        _roomsGrid.BorderStyle = BorderStyle.None;
        _roomsGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _roomsGrid.GridColor = Color.FromArgb(232, 236, 241);
        _roomsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _roomsGrid.ColumnHeadersHeight = 44;
        _roomsGrid.RowTemplate.Height = 40;
        _roomsGrid.EnableHeadersVisualStyles = false;
        _roomsGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(235, 240, 246);
        _roomsGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(31, 52, 78);
        _roomsGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10, FontStyle.Bold);
        _roomsGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(218, 232, 246);
        _roomsGrid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(31, 52, 78);
        _roomsGrid.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
        _roomsGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 251, 253);

        _roomsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Room",
            DataPropertyName = nameof(Room.RoomNumber),
            FillWeight = 16
        });
        _roomsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Type",
            DataPropertyName = nameof(Room.Type),
            FillWeight = 22
        });
        _roomsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Price per night",
            DataPropertyName = nameof(Room.PricePerNight),
            FillWeight = 28,
            MinimumWidth = 170,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Format = "N2 'GEL'",
                Alignment = DataGridViewContentAlignment.MiddleRight
            }
        });
        _roomsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Capacity",
            DataPropertyName = nameof(Room.Capacity),
            FillWeight = 16
        });
        _roomsGrid.Columns.Add(new DataGridViewCheckBoxColumn
        {
            HeaderText = "Active",
            DataPropertyName = nameof(Room.IsActive),
            FillWeight = 18
        });

        _roomsSource.DataSource = _rooms;
        _roomsGrid.DataSource = _roomsSource;
        _roomsGrid.SelectionChanged += (_, _) => UpdateSelectionButtons();
        _roomsGrid.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0)
                EditRoom_Click(this, EventArgs.Empty);
        };

        _statusLabel.Dock = DockStyle.Bottom;
        _statusLabel.Height = 34;
        _statusLabel.Padding = new Padding(20, 7, 0, 0);
        _statusLabel.ForeColor = Color.FromArgb(75, 85, 99);
        _statusLabel.BackColor = Color.White;
        _statusLabel.Text = "Connecting to database...";

        var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };
        body.Controls.Add(_roomsGrid);

        Controls.Add(body);
        Controls.Add(_statusLabel);
        Controls.Add(searchPanel);
        Controls.Add(toolbar);
        Controls.Add(header);

        UpdateSelectionButtons();
    }

    private static Button CreateButton(string text, EventHandler onClick, Color? color = null)
    {
        var button = new Button
        {
            Text = text,
            Width = 145,
            Height = 36,
            Margin = new Padding(0, 0, 10, 0),
            FlatStyle = FlatStyle.Flat,
            BackColor = color ?? Color.FromArgb(41, 92, 132),
            ForeColor = Color.White,
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = 0;
        button.Click += onClick;
        return button;
    }

    private async Task LoadRoomsAsync()
    {
        try
        {
            _rooms = await _roomRepository.GetAllAsync();
            ApplyRoomFilter();
            _statusLabel.Text = $"Connected  |  {_rooms.Count} room(s)";
        }
        catch (Exception ex)
        {
            _statusLabel.Text = "Database connection failed.";
            MessageBox.Show(
                "Could not load rooms from the local database.\n\n" + ex.Message,
                "Database error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void ApplyRoomFilter()
    {
        var query = _searchBox.Text.Trim();
        var filteredRooms = string.IsNullOrWhiteSpace(query)
            ? _rooms
            : _rooms.Where(room =>
                room.RoomNumber.ToString().Contains(query, StringComparison.OrdinalIgnoreCase) ||
                room.Type.ToString().Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

        _roomsSource.DataSource = filteredRooms;
        _roomsSource.ResetBindings(false);
        UpdateSelectionButtons();
    }

    private void UpdateSelectionButtons()
    {
        var hasSelection = SelectedRoom is not null;
        if (_editButton is not null)
            _editButton.Enabled = hasSelection;
        if (_deleteButton is not null)
            _deleteButton.Enabled = hasSelection;
    }

    private Room? SelectedRoom => _roomsGrid.CurrentRow?.DataBoundItem as Room;

    private async void AddRoom_Click(object? sender, EventArgs e)
    {
        using var dialog = new RoomDialog();
        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.Result is null)
            return;

        try
        {
            await _roomRepository.AddAsync(dialog.Result);
            await LoadRoomsAsync();
        }
        catch (Exception ex)
        {
            ShowOperationError(ex);
        }
    }

    private async void EditRoom_Click(object? sender, EventArgs e)
    {
        var selected = SelectedRoom;
        if (selected is null)
            return;

        using var dialog = new RoomDialog(selected);
        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.Result is null)
            return;

        try
        {
            await _roomRepository.UpdateAsync(selected.RoomNumber, dialog.Result);
            await LoadRoomsAsync();
        }
        catch (Exception ex)
        {
            ShowOperationError(ex);
        }
    }

    private async void DeleteRoom_Click(object? sender, EventArgs e)
    {
        var selected = SelectedRoom;
        if (selected is null)
            return;

        var answer = MessageBox.Show(
            $"Delete room {selected.RoomNumber}? This action cannot be undone.",
            "Confirm deletion",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);

        if (answer != DialogResult.Yes)
            return;

        try
        {
            await _roomRepository.DeleteAsync(selected.RoomNumber);
            await LoadRoomsAsync();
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
