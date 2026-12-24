namespace HotelManagementSystem;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;
    private Label titleLabel = null!;
    private Label roomsLabel = null!;
    private Label guestsLabel = null!;
    private Label bookingsLabel = null!;
    private Button roomsButton = null!;
    private Button guestsButton = null!;
    private Button bookingsButton = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        titleLabel = new Label();
        roomsLabel = new Label();
        guestsLabel = new Label();
        bookingsLabel = new Label();
        roomsButton = new Button();
        guestsButton = new Button();
        bookingsButton = new Button();
        SuspendLayout();
        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        titleLabel.Location = new Point(30, 25);
        titleLabel.Text = "Hotel Management System";
        roomsLabel.AutoSize = true;
        roomsLabel.Location = new Point(35, 95);
        roomsLabel.Text = "Rooms: 0";
        guestsLabel.AutoSize = true;
        guestsLabel.Location = new Point(35, 125);
        guestsLabel.Text = "Guests: 0";
        bookingsLabel.AutoSize = true;
        bookingsLabel.Location = new Point(35, 155);
        bookingsLabel.Text = "Bookings: 0";
        roomsButton.Location = new Point(35, 215);
        roomsButton.Size = new Size(150, 42);
        roomsButton.Text = "Manage rooms";
        roomsButton.Click += roomsButton_Click;
        guestsButton.Location = new Point(205, 215);
        guestsButton.Size = new Size(150, 42);
        guestsButton.Text = "Manage guests";
        guestsButton.Click += guestsButton_Click;
        bookingsButton.Location = new Point(375, 215);
        bookingsButton.Size = new Size(150, 42);
        bookingsButton.Text = "Manage bookings";
        bookingsButton.Click += bookingsButton_Click;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(565, 300);
        Controls.Add(titleLabel);
        Controls.Add(roomsLabel);
        Controls.Add(guestsLabel);
        Controls.Add(bookingsLabel);
        Controls.Add(roomsButton);
        Controls.Add(guestsButton);
        Controls.Add(bookingsButton);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Hotel Management";
        ResumeLayout(false);
        PerformLayout();
    }
}
