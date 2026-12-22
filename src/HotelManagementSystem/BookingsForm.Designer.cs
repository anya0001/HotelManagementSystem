namespace HotelManagementSystem;

public partial class BookingsForm
{
    private System.ComponentModel.IContainer components = null;
    private Label titleLabel;
    private Label guestLabel;
    private Label roomLabel;
    private Label checkInLabel;
    private Label checkOutLabel;
    private ComboBox guestBox;
    private ComboBox roomBox;
    private DateTimePicker checkInPicker;
    private DateTimePicker checkOutPicker;
    private Button createButton;
    private Button cancelButton;
    private Button checkInButton;
    private Button checkOutButton;
    private Button saveReceiptButton;
    private DataGridView bookingsGrid;
    private Label statusLabel;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        titleLabel = new Label();
        guestLabel = new Label();
        roomLabel = new Label();
        checkInLabel = new Label();
        checkOutLabel = new Label();
        guestBox = new ComboBox();
        roomBox = new ComboBox();
        checkInPicker = new DateTimePicker();
        checkOutPicker = new DateTimePicker();
        createButton = new Button();
        cancelButton = new Button();
        checkInButton = new Button();
        checkOutButton = new Button();
        saveReceiptButton = new Button();
        bookingsGrid = new DataGridView();
        statusLabel = new Label();

        ((System.ComponentModel.ISupportInitialize)bookingsGrid).BeginInit();
        SuspendLayout();

        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(31, 52, 78);
        titleLabel.Location = new Point(24, 18);
        titleLabel.Text = "Booking management";

        guestLabel.AutoSize = true;
        guestLabel.Location = new Point(26, 78);
        guestLabel.Text = "Guest";
        guestBox.DropDownStyle = ComboBoxStyle.DropDownList;
        guestBox.Location = new Point(26, 103);
        guestBox.Size = new Size(220, 28);

        roomLabel.AutoSize = true;
        roomLabel.Location = new Point(266, 78);
        roomLabel.Text = "Room";
        roomBox.DropDownStyle = ComboBoxStyle.DropDownList;
        roomBox.Location = new Point(266, 103);
        roomBox.Size = new Size(130, 28);

        checkInLabel.AutoSize = true;
        checkInLabel.Location = new Point(416, 78);
        checkInLabel.Text = "Check-in";
        checkInPicker.Format = DateTimePickerFormat.Short;
        checkInPicker.Location = new Point(416, 103);
        checkInPicker.Size = new Size(130, 27);

        checkOutLabel.AutoSize = true;
        checkOutLabel.Location = new Point(566, 78);
        checkOutLabel.Text = "Check-out";
        checkOutPicker.Format = DateTimePickerFormat.Short;
        checkOutPicker.Location = new Point(566, 103);
        checkOutPicker.Size = new Size(130, 27);

        createButton.BackColor = Color.FromArgb(41, 112, 82);
        createButton.FlatStyle = FlatStyle.Flat;
        createButton.FlatAppearance.BorderSize = 0;
        createButton.ForeColor = Color.White;
        createButton.Location = new Point(716, 99);
        createButton.Size = new Size(145, 36);
        createButton.Text = "Create booking";
        createButton.UseVisualStyleBackColor = false;

        bookingsGrid.AllowUserToAddRows = false;
        bookingsGrid.AllowUserToDeleteRows = false;
        bookingsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        bookingsGrid.BackgroundColor = Color.White;
        bookingsGrid.Location = new Point(26, 165);
        bookingsGrid.MultiSelect = false;
        bookingsGrid.ReadOnly = true;
        bookingsGrid.RowHeadersVisible = false;
        bookingsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        bookingsGrid.Size = new Size(835, 300);

        cancelButton.BackColor = Color.FromArgb(166, 65, 65);
        cancelButton.FlatStyle = FlatStyle.Flat;
        cancelButton.FlatAppearance.BorderSize = 0;
        cancelButton.ForeColor = Color.White;
        cancelButton.Location = new Point(26, 480);
        cancelButton.Size = new Size(150, 36);
        cancelButton.Text = "Cancel booking";
        cancelButton.UseVisualStyleBackColor = false;


        checkInButton.BackColor = Color.FromArgb(41, 112, 82);
        checkInButton.FlatStyle = FlatStyle.Flat;
        checkInButton.FlatAppearance.BorderSize = 0;
        checkInButton.ForeColor = Color.White;
        checkInButton.Location = new Point(190, 480);
        checkInButton.Size = new Size(130, 36);
        checkInButton.Text = "Check in";
        checkInButton.UseVisualStyleBackColor = false;

        checkOutButton.BackColor = Color.FromArgb(49, 91, 140);
        checkOutButton.FlatStyle = FlatStyle.Flat;
        checkOutButton.FlatAppearance.BorderSize = 0;
        checkOutButton.ForeColor = Color.White;
        checkOutButton.Location = new Point(334, 480);
        checkOutButton.Size = new Size(130, 36);
        checkOutButton.Text = "Check out";
        checkOutButton.UseVisualStyleBackColor = false;

        saveReceiptButton.BackColor = Color.FromArgb(76, 91, 112);
        saveReceiptButton.FlatStyle = FlatStyle.Flat;
        saveReceiptButton.FlatAppearance.BorderSize = 0;
        saveReceiptButton.ForeColor = Color.White;
        saveReceiptButton.Location = new Point(478, 480);
        saveReceiptButton.Size = new Size(150, 36);
        saveReceiptButton.Text = "Save receipt";
        saveReceiptButton.UseVisualStyleBackColor = false;

        statusLabel.AutoSize = true;
        statusLabel.Location = new Point(650, 490);
        statusLabel.Text = "Loading bookings...";

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 250);
        ClientSize = new Size(890, 550);
        Controls.Add(titleLabel);
        Controls.Add(guestLabel);
        Controls.Add(guestBox);
        Controls.Add(roomLabel);
        Controls.Add(roomBox);
        Controls.Add(checkInLabel);
        Controls.Add(checkInPicker);
        Controls.Add(checkOutLabel);
        Controls.Add(checkOutPicker);
        Controls.Add(createButton);
        Controls.Add(bookingsGrid);
        Controls.Add(cancelButton);
        Controls.Add(checkInButton);
        Controls.Add(checkOutButton);
        Controls.Add(saveReceiptButton);
        Controls.Add(statusLabel);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(910, 590);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Bookings";

        ((System.ComponentModel.ISupportInitialize)bookingsGrid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}