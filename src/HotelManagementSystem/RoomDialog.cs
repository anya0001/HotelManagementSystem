using HotelManagementSystem.Domain;

namespace HotelManagementSystem;

public partial class RoomDialog : Form
{
    public Room? Result { get; private set; }

    public RoomDialog(Room? room = null)
    {
        InitializeComponent();
        roomTypeBox.DataSource = Enum.GetValues(typeof(RoomType));

        if (room == null)
        {
            Text = "Add room";
            roomTypeBox.SelectedIndex = 0;
            activeCheckBox.Checked = true;
        }
        else
        {
            Text = "Edit room";
            roomNumberBox.Value = room.RoomNumber;
            roomTypeBox.SelectedItem = room.Type;
            priceBox.Value = room.PricePerNight;
            capacityBox.Value = room.Capacity;
            activeCheckBox.Checked = room.IsActive;
        }

        saveButton.Click += SaveButton_Click;
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        try
        {
            Result = new Room(
                (int)roomNumberBox.Value,
                (RoomType)roomTypeBox.SelectedItem!,
                priceBox.Value,
                (int)capacityBox.Value);

            Result.IsActive = activeCheckBox.Checked;
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Invalid room", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}