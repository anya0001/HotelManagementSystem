using HotelManagementSystem.Domain;

namespace HotelManagementSystem;

public sealed class RoomDialog : Form
{
    private readonly NumericUpDown _number = new();
    private readonly ComboBox _type = new();
    private readonly NumericUpDown _price = new();
    private readonly NumericUpDown _capacity = new();
    private readonly CheckBox _active = new();

    public Room? Result { get; private set; }

    public RoomDialog(Room? room = null)
    {
        Text = room is null ? "Add room" : "Edit room";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(380, 330);
        Font = new Font("Segoe UI", 10);

        _number.Minimum = 1;
        _number.Maximum = 999999;
        _price.Minimum = 0;
        _price.Maximum = 100000;
        _price.DecimalPlaces = 2;
        _price.Increment = 5;
        _capacity.Minimum = 1;
        _capacity.Maximum = 20;
        _type.DropDownStyle = ComboBoxStyle.DropDownList;
        _type.DataSource = Enum.GetValues<RoomType>();
        _active.Text = "Room is active";
        _active.Checked = true;

        if (room is not null)
        {
            _number.Value = room.RoomNumber;
            _type.SelectedItem = room.Type;
            _price.Value = room.PricePerNight;
            _capacity.Value = room.Capacity;
            _active.Checked = room.IsActive;
        }

        AddField("Room number", _number, 20);
        AddField("Room type", _type, 75);
        AddField("Price per night (GEL)", _price, 130);
        AddField("Capacity", _capacity, 185);
        _active.Location = new Point(150, 238);
        _active.AutoSize = true;

        var save = new Button { Text = "Save", DialogResult = DialogResult.None, Location = new Point(150, 275), Size = new Size(90, 34) };
        var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Location = new Point(250, 275), Size = new Size(90, 34) };
        save.Click += (_, _) => SaveRoom();

        Controls.Add(_active);
        Controls.Add(save);
        Controls.Add(cancel);
        AcceptButton = save;
        CancelButton = cancel;
    }

    private void AddField(string caption, Control input, int y)
    {
        Controls.Add(new Label { Text = caption, Location = new Point(20, y + 4), AutoSize = true });
        input.Location = new Point(175, y);
        input.Size = new Size(165, 28);
        Controls.Add(input);
    }

    private void SaveRoom()
    {
        try
        {
            Result = new Room(
                (int)_number.Value,
                (RoomType)_type.SelectedItem!,
                _price.Value,
                (int)_capacity.Value)
            {
                IsActive = _active.Checked
            };

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Invalid room", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
