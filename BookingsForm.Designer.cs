namespace HotelManagementSystem;

partial class BookingsForm
{
    private System.ComponentModel.IContainer components = null!;
    private DataGridView bookingsGrid = null!;
    private ComboBox guestBox = null!;
    private ComboBox roomBox = null!;
    private DateTimePicker checkInPicker = null!;
    private DateTimePicker checkOutPicker = null!;
    private Button addButton = null!;
    private Button cancelButton = null!;
    private Label guestLabel = null!;
    private Label roomLabel = null!;
    private Label checkInLabel = null!;
    private Label checkOutLabel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        bookingsGrid = new DataGridView();
        guestBox = new ComboBox();
        roomBox = new ComboBox();
        checkInPicker = new DateTimePicker();
        checkOutPicker = new DateTimePicker();
        addButton = new Button();
        cancelButton = new Button();
        guestLabel = new Label();
        roomLabel = new Label();
        checkInLabel = new Label();
        checkOutLabel = new Label();
        ((System.ComponentModel.ISupportInitialize)bookingsGrid).BeginInit();
        SuspendLayout();
        bookingsGrid.Location = new Point(20, 20);
        bookingsGrid.Size = new Size(700, 260);
        bookingsGrid.ReadOnly = true;
        bookingsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        bookingsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        bookingsGrid.MultiSelect = false;
        guestLabel.Location = new Point(20, 300);
        guestLabel.AutoSize = true;
        guestLabel.Text = "Guest";
        guestBox.Location = new Point(20, 325);
        guestBox.Size = new Size(150, 23);
        guestBox.DropDownStyle = ComboBoxStyle.DropDownList;
        roomLabel.Location = new Point(190, 300);
        roomLabel.AutoSize = true;
        roomLabel.Text = "Room";
        roomBox.Location = new Point(190, 325);
        roomBox.Size = new Size(100, 23);
        roomBox.DropDownStyle = ComboBoxStyle.DropDownList;
        checkInLabel.Location = new Point(310, 300);
        checkInLabel.AutoSize = true;
        checkInLabel.Text = "Check-in";
        checkInPicker.Location = new Point(310, 325);
        checkInPicker.Size = new Size(140, 23);
        checkOutLabel.Location = new Point(465, 300);
        checkOutLabel.AutoSize = true;
        checkOutLabel.Text = "Check-out";
        checkOutPicker.Location = new Point(465, 325);
        checkOutPicker.Size = new Size(140, 23);
        checkOutPicker.Value = DateTime.Today.AddDays(1);
        addButton.Location = new Point(20, 370);
        addButton.Size = new Size(120, 32);
        addButton.Text = "Add booking";
        addButton.Click += addButton_Click;
        cancelButton.Location = new Point(155, 370);
        cancelButton.Size = new Size(130, 32);
        cancelButton.Text = "Cancel booking";
        cancelButton.Click += cancelButton_Click;
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(745, 425);
        Controls.AddRange(new Control[] { bookingsGrid, guestLabel, guestBox, roomLabel, roomBox, checkInLabel, checkInPicker, checkOutLabel, checkOutPicker, addButton, cancelButton });
        StartPosition = FormStartPosition.CenterParent;
        Text = "Bookings";
        ((System.ComponentModel.ISupportInitialize)bookingsGrid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
