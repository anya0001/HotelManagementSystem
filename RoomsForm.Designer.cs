namespace HotelManagementSystem;

partial class RoomsForm
{
    private System.ComponentModel.IContainer components = null!;
    private Label titleLabel = null!;
    private Label subtitleLabel = null!;
    private DataGridView roomsGrid = null!;
    private Panel entryPanel = null!;
    private TextBox numberBox = null!;
    private TextBox typeBox = null!;
    private TextBox priceBox = null!;
    private Button addButton = null!;
    private Button deleteButton = null!;
    private Label numberLabel = null!;
    private Label typeLabel = null!;
    private Label priceLabel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        titleLabel = new Label();
        subtitleLabel = new Label();
        roomsGrid = new DataGridView();
        entryPanel = new Panel();
        numberBox = new TextBox();
        typeBox = new TextBox();
        priceBox = new TextBox();
        addButton = new Button();
        deleteButton = new Button();
        numberLabel = new Label();
        typeLabel = new Label();
        priceLabel = new Label();
        ((System.ComponentModel.ISupportInitialize)roomsGrid).BeginInit();
        entryPanel.SuspendLayout();
        SuspendLayout();
        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(35, 52, 72);
        titleLabel.Location = new Point(24, 18);
        titleLabel.Text = "Rooms";
        subtitleLabel.AutoSize = true;
        subtitleLabel.ForeColor = Color.FromArgb(105, 116, 128);
        subtitleLabel.Location = new Point(27, 58);
        subtitleLabel.Text = "View room details and add or remove rooms.";
        roomsGrid.BackgroundColor = Color.White;
        roomsGrid.BorderStyle = BorderStyle.FixedSingle;
        roomsGrid.Location = new Point(25, 95);
        roomsGrid.Size = new Size(750, 270);
        roomsGrid.ReadOnly = true;
        roomsGrid.AllowUserToAddRows = false;
        roomsGrid.AllowUserToDeleteRows = false;
        roomsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        roomsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        roomsGrid.MultiSelect = false;
        roomsGrid.RowHeadersVisible = false;
        roomsGrid.RowTemplate.Height = 32;
        roomsGrid.EnableHeadersVisualStyles = false;
        roomsGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(235, 240, 244);
        roomsGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(45, 58, 72);
        roomsGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        roomsGrid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
        roomsGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(215, 229, 240);
        roomsGrid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(35, 52, 72);
        roomsGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        entryPanel.BackColor = Color.White;
        entryPanel.BorderStyle = BorderStyle.FixedSingle;
        entryPanel.Location = new Point(25, 385);
        entryPanel.Size = new Size(750, 112);
        entryPanel.Controls.AddRange(new Control[] { numberLabel, numberBox, typeLabel, typeBox, priceLabel, priceBox, addButton, deleteButton });
        numberLabel.AutoSize = true;
        numberLabel.Location = new Point(15, 12);
        numberLabel.Text = "Room number";
        numberBox.Location = new Point(15, 39);
        numberBox.Size = new Size(125, 25);
        typeLabel.AutoSize = true;
        typeLabel.Location = new Point(160, 12);
        typeLabel.Text = "Room type";
        typeBox.Location = new Point(160, 39);
        typeBox.Size = new Size(165, 25);
        priceLabel.AutoSize = true;
        priceLabel.Location = new Point(345, 12);
        priceLabel.Text = "Price per night (GEL)";
        priceBox.Location = new Point(345, 39);
        priceBox.Size = new Size(145, 25);
        addButton.BackColor = Color.FromArgb(48, 91, 125);
        addButton.FlatStyle = FlatStyle.Flat;
        addButton.FlatAppearance.BorderSize = 0;
        addButton.ForeColor = Color.White;
        addButton.Location = new Point(515, 35);
        addButton.Size = new Size(100, 34);
        addButton.Text = "Add room";
        addButton.UseVisualStyleBackColor = false;
        addButton.Click += addButton_Click;
        deleteButton.BackColor = Color.FromArgb(245, 247, 249);
        deleteButton.FlatStyle = FlatStyle.Flat;
        deleteButton.FlatAppearance.BorderColor = Color.FromArgb(205, 212, 219);
        deleteButton.ForeColor = Color.FromArgb(65, 75, 85);
        deleteButton.Location = new Point(630, 35);
        deleteButton.Size = new Size(100, 34);
        deleteButton.Text = "Delete";
        deleteButton.UseVisualStyleBackColor = false;
        deleteButton.Click += deleteButton_Click;
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 249);
        ClientSize = new Size(800, 520);
        Controls.Add(titleLabel);
        Controls.Add(subtitleLabel);
        Controls.Add(roomsGrid);
        Controls.Add(entryPanel);
        Font = new Font("Segoe UI", 9F);
        MinimumSize = new Size(816, 559);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Rooms";
        ((System.ComponentModel.ISupportInitialize)roomsGrid).EndInit();
        entryPanel.ResumeLayout(false);
        entryPanel.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}