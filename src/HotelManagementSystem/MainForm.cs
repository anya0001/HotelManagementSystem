using HotelManagementSystem.Domain;
using HotelManagementSystem.Services;

namespace HotelManagementSystem;

public class MainForm : Form
{
    private readonly DataGridView _roomsGrid = new();
    private readonly BindingSource _roomsSource = new();
    private readonly List<Room> _rooms = new();
    private readonly BookingService _bookingService = new();

    public MainForm()
    {
        Text = "Hotel Management System";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(850, 520);
        Size = new Size(1050, 650);
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 10);

        BuildInterface();
        LoadSampleRooms();
    }

    private void BuildInterface()
    {
        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 92,
            BackColor = Color.FromArgb(31, 52, 78),
            Padding = new Padding(24, 16, 24, 12)
        };

        var title = new Label
        {
            Text = "HOTEL MANAGEMENT",
            ForeColor = Color.White,
            Font = new Font("Segoe UI Semibold", 18, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(24, 16)
        };

        var subtitle = new Label
        {
            Text = "Rooms overview",
            ForeColor = Color.FromArgb(210, 220, 232),
            AutoSize = true,
            Location = new Point(26, 52)
        };

        header.Controls.Add(title);
        header.Controls.Add(subtitle);

        var content = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(24)
        };

        var sectionTitle = new Label
        {
            Text = "Rooms",
            Font = new Font("Segoe UI Semibold", 15, FontStyle.Bold),
            ForeColor = Color.FromArgb(35, 48, 65),
            AutoSize = true,
            Location = new Point(24, 20)
        };

        _roomsGrid.Location = new Point(24, 62);
        _roomsGrid.Size = new Size(950, 420);
        _roomsGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _roomsGrid.AutoGenerateColumns = false;
        _roomsGrid.AllowUserToAddRows = false;
        _roomsGrid.ReadOnly = true;
        _roomsGrid.RowHeadersVisible = false;
        _roomsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _roomsGrid.MultiSelect = false;
        _roomsGrid.BackgroundColor = Color.White;
        _roomsGrid.BorderStyle = BorderStyle.None;
        _roomsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        _roomsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Room",
            DataPropertyName = nameof(Room.RoomNumber)
        });
        _roomsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Type",
            DataPropertyName = nameof(Room.Type)
        });
        _roomsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Price / night",
            DataPropertyName = nameof(Room.PricePerNight),
            DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }
        });
        _roomsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Capacity",
            DataPropertyName = nameof(Room.Capacity)
        });
        _roomsGrid.Columns.Add(new DataGridViewCheckBoxColumn
        {
            HeaderText = "Active",
            DataPropertyName = nameof(Room.IsActive)
        });

        _roomsSource.DataSource = _rooms;
        _roomsGrid.DataSource = _roomsSource;

        var addRoomButton = new Button
        {
            Text = "Add sample room",
            Location = new Point(24, 500),
            Size = new Size(160, 38),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
            BackColor = Color.FromArgb(41, 92, 132),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        addRoomButton.FlatAppearance.BorderSize = 0;
        addRoomButton.Click += AddSampleRoomButton_Click;

        content.Controls.Add(sectionTitle);
        content.Controls.Add(_roomsGrid);
        content.Controls.Add(addRoomButton);

        Controls.Add(content);
        Controls.Add(header);
    }

    private void LoadSampleRooms()
    {
        _rooms.Add(new Room(101, RoomType.Single, 85m, 1));
        _rooms.Add(new Room(102, RoomType.Double, 120m, 2));
        _rooms.Add(new Room(201, RoomType.Family, 185m, 4));
        _rooms.Add(new Room(301, RoomType.Suite, 260m, 2));

        _roomsSource.ResetBindings(false);
    }

    private void AddSampleRoomButton_Click(object? sender, EventArgs e)
    {
        var nextRoomNumber = _rooms.Count == 0
            ? 101
            : _rooms.Max(room => room.RoomNumber) + 1;

        _rooms.Add(new Room(nextRoomNumber, RoomType.Double, 120m, 2));
        _roomsSource.ResetBindings(false);
    }
}
