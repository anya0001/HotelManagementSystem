namespace HotelManagementSystem;

public partial class MainForm
{
    private System.ComponentModel.IContainer components = null;
    private Panel headerPanel;
    private Label titleLabel;
    private Label subtitleLabel;
    private Panel toolbarPanel;
    private Button addButton;
    private Button editButton;
    private Button deleteButton;
    private Button refreshButton;
    private Button guestsButton;
    private Button bookingsButton;
    private Panel searchPanel;
    private Label searchLabel;
    private TextBox searchBox;
    private Panel bodyPanel;
    private DataGridView roomsGrid;
    private Label statusLabel;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        headerPanel = new Panel();
        titleLabel = new Label();
        subtitleLabel = new Label();
        toolbarPanel = new Panel();
        addButton = new Button();
        editButton = new Button();
        deleteButton = new Button();
        refreshButton = new Button();
        guestsButton = new Button();
        bookingsButton = new Button();
        searchPanel = new Panel();
        searchLabel = new Label();
        searchBox = new TextBox();
        bodyPanel = new Panel();
        roomsGrid = new DataGridView();
        statusLabel = new Label();

        headerPanel.SuspendLayout();
        toolbarPanel.SuspendLayout();
        searchPanel.SuspendLayout();
        bodyPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)roomsGrid).BeginInit();
        SuspendLayout();

        headerPanel.BackColor = Color.FromArgb(31, 52, 78);
        headerPanel.Controls.Add(titleLabel);
        headerPanel.Controls.Add(subtitleLabel);
        headerPanel.Dock = DockStyle.Top;
        headerPanel.Height = 100;

        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
        titleLabel.ForeColor = Color.White;
        titleLabel.Location = new Point(24, 15);
        titleLabel.Text = "HOTEL MANAGEMENT";

        subtitleLabel.AutoSize = true;
        subtitleLabel.ForeColor = Color.FromArgb(210, 220, 232);
        subtitleLabel.Location = new Point(26, 55);
        subtitleLabel.Text = "Rooms management";

        toolbarPanel.BackColor = Color.White;
        toolbarPanel.Controls.Add(addButton);
        toolbarPanel.Controls.Add(editButton);
        toolbarPanel.Controls.Add(deleteButton);
        toolbarPanel.Controls.Add(refreshButton);
        toolbarPanel.Controls.Add(guestsButton);
        toolbarPanel.Controls.Add(bookingsButton);
        toolbarPanel.Dock = DockStyle.Top;
        toolbarPanel.Height = 62;
        toolbarPanel.Padding = new Padding(20, 12, 20, 8);

        addButton.BackColor = Color.FromArgb(41, 112, 82);
        addButton.FlatStyle = FlatStyle.Flat;
        addButton.FlatAppearance.BorderSize = 0;
        addButton.ForeColor = Color.White;
        addButton.Location = new Point(20, 12);
        addButton.Size = new Size(145, 36);
        addButton.Text = "Add room";
        addButton.UseVisualStyleBackColor = false;

        editButton.BackColor = Color.FromArgb(41, 92, 132);
        editButton.FlatStyle = FlatStyle.Flat;
        editButton.FlatAppearance.BorderSize = 0;
        editButton.ForeColor = Color.White;
        editButton.Location = new Point(175, 12);
        editButton.Size = new Size(145, 36);
        editButton.Text = "Edit selected";
        editButton.UseVisualStyleBackColor = false;

        deleteButton.BackColor = Color.FromArgb(166, 65, 65);
        deleteButton.FlatStyle = FlatStyle.Flat;
        deleteButton.FlatAppearance.BorderSize = 0;
        deleteButton.ForeColor = Color.White;
        deleteButton.Location = new Point(330, 12);
        deleteButton.Size = new Size(145, 36);
        deleteButton.Text = "Delete selected";
        deleteButton.UseVisualStyleBackColor = false;

        refreshButton.BackColor = Color.FromArgb(41, 92, 132);
        refreshButton.FlatStyle = FlatStyle.Flat;
        refreshButton.FlatAppearance.BorderSize = 0;
        refreshButton.ForeColor = Color.White;
        refreshButton.Location = new Point(485, 12);
        refreshButton.Size = new Size(110, 36);
        refreshButton.Text = "Refresh";
        refreshButton.UseVisualStyleBackColor = false;

        guestsButton.BackColor = Color.FromArgb(31, 52, 78);
        guestsButton.FlatStyle = FlatStyle.Flat;
        guestsButton.FlatAppearance.BorderSize = 0;
        guestsButton.ForeColor = Color.White;
        guestsButton.Location = new Point(605, 12);
        guestsButton.Size = new Size(145, 36);
        guestsButton.Text = "Manage guests";
        guestsButton.UseVisualStyleBackColor = false;

        bookingsButton.BackColor = Color.FromArgb(31, 52, 78);
        bookingsButton.FlatStyle = FlatStyle.Flat;
        bookingsButton.FlatAppearance.BorderSize = 0;
        bookingsButton.ForeColor = Color.White;
        bookingsButton.Location = new Point(760, 12);
        bookingsButton.Size = new Size(145, 36);
        bookingsButton.Text = "Manage bookings";
        bookingsButton.UseVisualStyleBackColor = false;

        searchPanel.BackColor = Color.FromArgb(245, 247, 250);
        searchPanel.Controls.Add(searchLabel);
        searchPanel.Controls.Add(searchBox);
        searchPanel.Dock = DockStyle.Top;
        searchPanel.Height = 58;

        searchLabel.AutoSize = true;
        searchLabel.ForeColor = Color.FromArgb(55, 65, 81);
        searchLabel.Location = new Point(20, 17);
        searchLabel.Text = "Search rooms";

        searchBox.BorderStyle = BorderStyle.FixedSingle;
        searchBox.Location = new Point(135, 11);
        searchBox.Size = new Size(300, 25);

        bodyPanel.Dock = DockStyle.Fill;
        bodyPanel.Padding = new Padding(20);
        bodyPanel.Controls.Add(roomsGrid);

        roomsGrid.AllowUserToAddRows = false;
        roomsGrid.AllowUserToDeleteRows = false;
        roomsGrid.AutoGenerateColumns = false;
        roomsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        roomsGrid.BackgroundColor = Color.White;
        roomsGrid.BorderStyle = BorderStyle.None;
        roomsGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        roomsGrid.ColumnHeadersHeight = 44;
        roomsGrid.Dock = DockStyle.Fill;
        roomsGrid.EnableHeadersVisualStyles = false;
        roomsGrid.GridColor = Color.FromArgb(232, 236, 241);
        roomsGrid.MultiSelect = false;
        roomsGrid.ReadOnly = true;
        roomsGrid.RowHeadersVisible = false;
        roomsGrid.RowTemplate.Height = 40;
        roomsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        roomsGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(235, 240, 246);
        roomsGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(31, 52, 78);
        roomsGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        roomsGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(218, 232, 246);
        roomsGrid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(31, 52, 78);
        roomsGrid.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
        roomsGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 251, 253);

        roomsGrid.Columns.Add(new DataGridViewTextBoxColumn {
            HeaderText = "Room", DataPropertyName = "RoomNumber", FillWeight = 16
        });
        roomsGrid.Columns.Add(new DataGridViewTextBoxColumn {
            HeaderText = "Type", DataPropertyName = "Type", FillWeight = 22
        });
        roomsGrid.Columns.Add(new DataGridViewTextBoxColumn {
            HeaderText = "Price per night (GEL)", DataPropertyName = "PricePerNight", FillWeight = 28,
            MinimumWidth = 170,
            DefaultCellStyle = new DataGridViewCellStyle {
                Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight
            }
        });
        roomsGrid.Columns.Add(new DataGridViewTextBoxColumn {
            HeaderText = "Capacity", DataPropertyName = "Capacity", FillWeight = 16
        });
        roomsGrid.Columns.Add(new DataGridViewCheckBoxColumn {
            HeaderText = "Active", DataPropertyName = "IsActive", FillWeight = 18
        });

        statusLabel.BackColor = Color.White;
        statusLabel.Dock = DockStyle.Bottom;
        statusLabel.ForeColor = Color.FromArgb(75, 85, 99);
        statusLabel.Height = 34;
        statusLabel.Padding = new Padding(20, 7, 0, 0);
        statusLabel.Text = "Connecting to database...";

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 250);
        ClientSize = new Size(1100, 700);
        Controls.Add(bodyPanel);
        Controls.Add(statusLabel);
        Controls.Add(searchPanel);
        Controls.Add(toolbarPanel);
        Controls.Add(headerPanel);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(900, 560);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Hotel Management System";
        bookingsButton.Click += BookingsButton_Click;
        Shown += MainForm_Shown;

        headerPanel.ResumeLayout(false);
        headerPanel.PerformLayout();
        toolbarPanel.ResumeLayout(false);
        searchPanel.ResumeLayout(false);
        searchPanel.PerformLayout();
        bodyPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)roomsGrid).EndInit();
        ResumeLayout(false);
    }
}