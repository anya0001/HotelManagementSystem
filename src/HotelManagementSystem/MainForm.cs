using HotelManagementSystem.Data;
using HotelManagementSystem.Domain;

namespace HotelManagementSystem;

public class MainForm : Form
{
    private readonly RoomRepository _roomRepository = new();
    private readonly DataGridView _roomsGrid = new();
    private readonly BindingSource _roomsSource = new();
    private readonly Label _statusLabel = new();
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

        toolbar.Controls.Add(CreateButton("Add room", AddRoom_Click));
        toolbar.Controls.Add(CreateButton("Edit selected", EditRoom_Click));
        toolbar.Controls.Add(CreateButton("Delete selected", DeleteRoom_Click));
        toolbar.Controls.Add(CreateButton("Refresh", async (_, _) => await LoadRoomsAsync()));

        _roomsGrid.Dock = DockStyle.Fill;
        _roomsGrid.AutoGenerateColumns = false;
        _roomsGrid.AllowUserToAddRows = false;
        _roomsGrid.ReadOnly = true;
        _roomsGrid.RowHeadersVisible = false;
        _roomsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _roomsGrid.MultiSelect = false;
        _roomsGrid.BackgroundColor = Color.White;
        _roomsGrid.BorderStyle = BorderStyle.None;
        _roomsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _roomsGrid.ColumnHeadersHeight = 42;
        _roomsGrid.RowTemplate.Height = 36;

        _roomsGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Room", DataPropertyName = nameof(Room.RoomNumber) });
        _roomsGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Type", DataPropertyName = nameof(Room.Type) });
        _roomsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Price / night (GEL)",
            DataPropertyName = nameof(Room.PricePerNight),
            DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
        });
        _roomsGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Capacity", DataPropertyName = nameof(Room.Capacity) });
        _roomsGrid.Columns.Add(new DataGridViewCheckBoxColumn { HeaderText = "Active", DataPropertyName = nameof(Room.IsActive) });

        _roomsSource.DataSource = _rooms;
        _roomsGrid.DataSource = _roomsSource;

        _statusLabel.Dock = DockStyle.Bottom;
        _statusLabel.Height = 32;
        _statusLabel.Padding = new Padding(20, 6, 0, 0);
        _statusLabel.ForeColor = Color.FromArgb(75, 85, 99);
        _statusLabel.Text = "Connecting to database...";

        var body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };
        body.Controls.Add(_roomsGrid);

        Controls.Add(body);
        Controls.Add(_statusLabel);
        Controls.Add(toolbar);
        Controls.Add(header);
    }

    private static Button CreateButton(string text, EventHandler onClick)
    {
        var button = new Button
        {
            Text = text,
            Width = 145,
            Height = 36,
            Margin = new Padding(0, 0, 10, 0),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(41, 92, 132),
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
            _roomsSource.DataSource = _rooms;
            _roomsSource.ResetBindings(false);
            _statusLabel.Text = $"Connected | {_rooms.Count} room(s)";
        }
        catch (Exception ex)
        {
            _statusLabel.Text = "Database connection failed.";
            MessageBox.Show(
                "Could not load rooms from SQL Server LocalDB. Make sure LocalDB is installed and database/01_CreateSchema.sql has been executed.\n\n" + ex.Message,
                "Database error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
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
        {
            MessageBox.Show("Select a room first.");
            return;
        }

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
        {
            MessageBox.Show("Select a room first.");
            return;
        }

        var answer = MessageBox.Show(
            $"Delete room {selected.RoomNumber}?",
            "Confirm deletion",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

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
