namespace HotelManagementSystem;

public partial class GuestsForm
{
    private System.ComponentModel.IContainer components = null;
    private Label titleLabel;
    private Label nameLabel;
    private Label phoneLabel;
    private Label emailLabel;
    private TextBox nameBox;
    private TextBox phoneBox;
    private TextBox emailBox;
    private Button addButton;
    private Button updateButton;
    private Button deleteButton;
    private Button clearButton;
    private DataGridView guestsGrid;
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
        nameLabel = new Label();
        phoneLabel = new Label();
        emailLabel = new Label();
        nameBox = new TextBox();
        phoneBox = new TextBox();
        emailBox = new TextBox();
        addButton = new Button();
        updateButton = new Button();
        deleteButton = new Button();
        clearButton = new Button();
        guestsGrid = new DataGridView();
        statusLabel = new Label();

        ((System.ComponentModel.ISupportInitialize)guestsGrid).BeginInit();
        SuspendLayout();

        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(31, 52, 78);
        titleLabel.Location = new Point(24, 18);
        titleLabel.Text = "Guest management";

        nameLabel.AutoSize = true;
        nameLabel.Location = new Point(26, 83);
        nameLabel.Text = "Full name";
        nameBox.Location = new Point(26, 108);
        nameBox.Size = new Size(250, 27);

        phoneLabel.AutoSize = true;
        phoneLabel.Location = new Point(296, 83);
        phoneLabel.Text = "Phone number";
        phoneBox.Location = new Point(296, 108);
        phoneBox.Size = new Size(220, 27);

        emailLabel.AutoSize = true;
        emailLabel.Location = new Point(536, 83);
        emailLabel.Text = "Email (optional)";
        emailBox.Location = new Point(536, 108);
        emailBox.Size = new Size(260, 27);

        addButton.Location = new Point(26, 155);
        addButton.Size = new Size(115, 36);
        addButton.Text = "Add guest";

        updateButton.Location = new Point(151, 155);
        updateButton.Size = new Size(125, 36);
        updateButton.Text = "Update";

        deleteButton.Location = new Point(286, 155);
        deleteButton.Size = new Size(115, 36);
        deleteButton.Text = "Delete";

        clearButton.Location = new Point(411, 155);
        clearButton.Size = new Size(115, 36);
        clearButton.Text = "Clear";

        guestsGrid.AllowUserToAddRows = false;
        guestsGrid.AllowUserToDeleteRows = false;
        guestsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        guestsGrid.BackgroundColor = Color.White;
        guestsGrid.Location = new Point(26, 215);
        guestsGrid.MultiSelect = false;
        guestsGrid.ReadOnly = true;
        guestsGrid.RowHeadersVisible = false;
        guestsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        guestsGrid.Size = new Size(880, 300);

        statusLabel.AutoSize = true;
        statusLabel.Location = new Point(26, 535);
        statusLabel.Text = "Loading guests...";

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 250);
        ClientSize = new Size(940, 590);
        Controls.Add(titleLabel);
        Controls.Add(nameLabel);
        Controls.Add(nameBox);
        Controls.Add(phoneLabel);
        Controls.Add(phoneBox);
        Controls.Add(emailLabel);
        Controls.Add(emailBox);
        Controls.Add(addButton);
        Controls.Add(updateButton);
        Controls.Add(deleteButton);
        Controls.Add(clearButton);
        Controls.Add(guestsGrid);
        Controls.Add(statusLabel);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(960, 640);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Guests";

        ((System.ComponentModel.ISupportInitialize)guestsGrid).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}