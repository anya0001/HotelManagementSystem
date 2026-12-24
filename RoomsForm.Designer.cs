namespace HotelManagementSystem;

partial class RoomsForm
{
    private System.ComponentModel.IContainer components = null!;
    private DataGridView roomsGrid = null!;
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
        roomsGrid = new DataGridView();
        numberBox = new TextBox();
        typeBox = new TextBox();
        priceBox = new TextBox();
        addButton = new Button();
        deleteButton = new Button();
        numberLabel = new Label();
        typeLabel = new Label();
        priceLabel = new Label();
        ((System.ComponentModel.ISupportInitialize)roomsGrid).BeginInit();
        SuspendLayout();
        roomsGrid.Location = new Point(20, 20);
        roomsGrid.Size = new Size(620, 260);
        roomsGrid.ReadOnly = true;
        roomsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        roomsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        roomsGrid.MultiSelect = false;
        numberLabel.Location = new Point(20, 300);
        numberLabel.AutoSize = true;
        numberLabel.Text = "Room number";
        numberBox.Location = new Point(20, 325);
        numberBox.Size = new Size(120, 23);
        typeLabel.Location = new Point(160, 300);
        typeLabel.AutoSize = true;
        typeLabel.Text = "Room type";
        typeBox.Location = new Point(160, 325);
        typeBox.Size = new Size(150, 23);
        priceLabel.Location = new Point(330, 300);
        priceLabel.AutoSize = true;
        priceLabel.Text = "Price per night (GEL)";
        priceBox.Location = new Point(330, 325);
        priceBox.Size = new Size(130, 23);
        addButton.Location = new Point(480, 320);
        addButton.Size = new Size(75, 32);
        addButton.Text = "Add";
        addButton.Click += addButton_Click;
        deleteButton.Location = new Point(565, 320);
        deleteButton.Size = new Size(75, 32);
        deleteButton.Text = "Delete";
        deleteButton.Click += deleteButton_Click;
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(665, 375);
        Controls.AddRange(new Control[] { roomsGrid, numberLabel, numberBox, typeLabel, typeBox, priceLabel, priceBox, addButton, deleteButton });
        StartPosition = FormStartPosition.CenterParent;
        Text = "Rooms";
        ((System.ComponentModel.ISupportInitialize)roomsGrid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
