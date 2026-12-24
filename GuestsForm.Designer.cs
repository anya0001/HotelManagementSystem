namespace HotelManagementSystem;

partial class GuestsForm
{
    private System.ComponentModel.IContainer components = null!;
    private DataGridView guestsGrid = null!;
    private TextBox nameBox = null!;
    private TextBox phoneBox = null!;
    private Button addButton = null!;
    private Button deleteButton = null!;
    private Label nameLabel = null!;
    private Label phoneLabel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        guestsGrid = new DataGridView();
        nameBox = new TextBox();
        phoneBox = new TextBox();
        addButton = new Button();
        deleteButton = new Button();
        nameLabel = new Label();
        phoneLabel = new Label();
        ((System.ComponentModel.ISupportInitialize)guestsGrid).BeginInit();
        SuspendLayout();
        guestsGrid.Location = new Point(20, 20);
        guestsGrid.Size = new Size(620, 260);
        guestsGrid.ReadOnly = true;
        guestsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        guestsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        guestsGrid.MultiSelect = false;
        nameLabel.Location = new Point(20, 300);
        nameLabel.AutoSize = true;
        nameLabel.Text = "Full name";
        nameBox.Location = new Point(20, 325);
        nameBox.Size = new Size(240, 23);
        phoneLabel.Location = new Point(285, 300);
        phoneLabel.AutoSize = true;
        phoneLabel.Text = "Phone";
        phoneBox.Location = new Point(285, 325);
        phoneBox.Size = new Size(180, 23);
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
        Controls.AddRange(new Control[] { guestsGrid, nameLabel, nameBox, phoneLabel, phoneBox, addButton, deleteButton });
        StartPosition = FormStartPosition.CenterParent;
        Text = "Guests";
        ((System.ComponentModel.ISupportInitialize)guestsGrid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
