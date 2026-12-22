namespace HotelManagementSystem;

public partial class RoomDialog
{
    private System.ComponentModel.IContainer components = null;
    private Label roomNumberLabel;
    private NumericUpDown roomNumberBox;
    private Label roomTypeLabel;
    private ComboBox roomTypeBox;
    private Label priceLabel;
    private NumericUpDown priceBox;
    private Label capacityLabel;
    private NumericUpDown capacityBox;
    private CheckBox activeCheckBox;
    private Button saveButton;
    private Button cancelButton;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        roomNumberLabel = new Label();
        roomNumberBox = new NumericUpDown();
        roomTypeLabel = new Label();
        roomTypeBox = new ComboBox();
        priceLabel = new Label();
        priceBox = new NumericUpDown();
        capacityLabel = new Label();
        capacityBox = new NumericUpDown();
        activeCheckBox = new CheckBox();
        saveButton = new Button();
        cancelButton = new Button();

        ((System.ComponentModel.ISupportInitialize)roomNumberBox).BeginInit();
        ((System.ComponentModel.ISupportInitialize)priceBox).BeginInit();
        ((System.ComponentModel.ISupportInitialize)capacityBox).BeginInit();
        SuspendLayout();

        roomNumberLabel.AutoSize = true;
        roomNumberLabel.Location = new Point(20, 24);
        roomNumberLabel.Text = "Room number";
        roomNumberBox.Location = new Point(175, 20);
        roomNumberBox.Size = new Size(165, 25);
        roomNumberBox.Minimum = 1;
        roomNumberBox.Maximum = 999999;

        roomTypeLabel.AutoSize = true;
        roomTypeLabel.Location = new Point(20, 79);
        roomTypeLabel.Text = "Room type";
        roomTypeBox.DropDownStyle = ComboBoxStyle.DropDownList;
        roomTypeBox.Location = new Point(175, 75);
        roomTypeBox.Size = new Size(165, 25);

        priceLabel.AutoSize = true;
        priceLabel.Location = new Point(20, 134);
        priceLabel.Text = "Price per night (GEL)";
        priceBox.Location = new Point(175, 130);
        priceBox.Size = new Size(165, 25);
        priceBox.DecimalPlaces = 2;
        priceBox.Increment = 5;
        priceBox.Maximum = 100000;

        capacityLabel.AutoSize = true;
        capacityLabel.Location = new Point(20, 189);
        capacityLabel.Text = "Capacity";
        capacityBox.Location = new Point(175, 185);
        capacityBox.Size = new Size(165, 25);
        capacityBox.Minimum = 1;
        capacityBox.Maximum = 20;

        activeCheckBox.AutoSize = true;
        activeCheckBox.Location = new Point(175, 238);
        activeCheckBox.Text = "Room is active";

        saveButton.Location = new Point(150, 275);
        saveButton.Size = new Size(90, 34);
        saveButton.Text = "Save";

        cancelButton.DialogResult = DialogResult.Cancel;
        cancelButton.Location = new Point(250, 275);
        cancelButton.Size = new Size(90, 34);
        cancelButton.Text = "Cancel";

        AcceptButton = saveButton;
        CancelButton = cancelButton;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(380, 330);
        Controls.Add(roomNumberLabel);
        Controls.Add(roomNumberBox);
        Controls.Add(roomTypeLabel);
        Controls.Add(roomTypeBox);
        Controls.Add(priceLabel);
        Controls.Add(priceBox);
        Controls.Add(capacityLabel);
        Controls.Add(capacityBox);
        Controls.Add(activeCheckBox);
        Controls.Add(saveButton);
        Controls.Add(cancelButton);
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "RoomDialog";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Room";

        ((System.ComponentModel.ISupportInitialize)roomNumberBox).EndInit();
        ((System.ComponentModel.ISupportInitialize)priceBox).EndInit();
        ((System.ComponentModel.ISupportInitialize)capacityBox).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}