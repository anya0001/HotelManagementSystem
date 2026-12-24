namespace HotelManagementSystem;

partial class GuestsForm
{
    private System.ComponentModel.IContainer components = null!;
    private Label titleLabel = null!;
    private Label subtitleLabel = null!;
    private DataGridView guestsGrid = null!;
    private Panel entryPanel = null!;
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
        titleLabel = new Label();
        subtitleLabel = new Label();
        guestsGrid = new DataGridView();
        entryPanel = new Panel();
        nameBox = new TextBox();
        phoneBox = new TextBox();
        addButton = new Button();
        deleteButton = new Button();
        nameLabel = new Label();
        phoneLabel = new Label();
        ((System.ComponentModel.ISupportInitialize)guestsGrid).BeginInit();
        entryPanel.SuspendLayout();
        SuspendLayout();
        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(35, 52, 72);
        titleLabel.Location = new Point(24, 18);
        titleLabel.Text = "Guests";
        subtitleLabel.AutoSize = true;
        subtitleLabel.ForeColor = Color.FromArgb(105, 116, 128);
        subtitleLabel.Location = new Point(27, 58);
        subtitleLabel.Text = "Keep guest contact details up to date.";
        guestsGrid.BackgroundColor = Color.White;
        guestsGrid.BorderStyle = BorderStyle.FixedSingle;
        guestsGrid.Location = new Point(25, 95);
        guestsGrid.Size = new Size(750, 270);
        guestsGrid.ReadOnly = true;
        guestsGrid.AllowUserToAddRows = false;
        guestsGrid.AllowUserToDeleteRows = false;
        guestsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        guestsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        guestsGrid.MultiSelect = false;
        guestsGrid.RowHeadersVisible = false;
        guestsGrid.RowTemplate.Height = 32;
        guestsGrid.EnableHeadersVisualStyles = false;
        guestsGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(235, 240, 244);
        guestsGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(45, 58, 72);
        guestsGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        guestsGrid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
        guestsGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(215, 229, 240);
        guestsGrid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(35, 52, 72);
        guestsGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        entryPanel.BackColor = Color.White;
        entryPanel.BorderStyle = BorderStyle.FixedSingle;
        entryPanel.Location = new Point(25, 385);
        entryPanel.Size = new Size(750, 112);
        entryPanel.Controls.AddRange(new Control[] { nameLabel, nameBox, phoneLabel, phoneBox, addButton, deleteButton });
        nameLabel.AutoSize = true;
        nameLabel.Location = new Point(15, 12);
        nameLabel.Text = "Full name";
        nameBox.Location = new Point(15, 39);
        nameBox.Size = new Size(260, 25);
        phoneLabel.AutoSize = true;
        phoneLabel.Location = new Point(300, 12);
        phoneLabel.Text = "Phone number";
        phoneBox.Location = new Point(300, 39);
        phoneBox.Size = new Size(190, 25);
        addButton.BackColor = Color.FromArgb(48, 91, 125);
        addButton.FlatStyle = FlatStyle.Flat;
        addButton.FlatAppearance.BorderSize = 0;
        addButton.ForeColor = Color.White;
        addButton.Location = new Point(515, 35);
        addButton.Size = new Size(100, 34);
        addButton.Text = "Add guest";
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
        Controls.Add(guestsGrid);
        Controls.Add(entryPanel);
        Font = new Font("Segoe UI", 9F);
        MinimumSize = new Size(816, 559);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Guests";
        ((System.ComponentModel.ISupportInitialize)guestsGrid).EndInit();
        entryPanel.ResumeLayout(false);
        entryPanel.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}