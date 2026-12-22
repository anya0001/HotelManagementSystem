using HotelManagementSystem.Data;
using HotelManagementSystem.Domain;

namespace HotelManagementSystem;

public partial class GuestsForm : Form
{
    private readonly GuestRepository _guestRepository = new GuestRepository();
    private readonly BindingSource _guestsSource = new BindingSource();

    public GuestsForm()
    {
        InitializeComponent();
        guestsGrid.DataSource = _guestsSource;

        addButton.Click += AddButton_Click;
        updateButton.Click += UpdateButton_Click;
        deleteButton.Click += DeleteButton_Click;
        clearButton.Click += ClearButton_Click;
        guestsGrid.SelectionChanged += GuestsGrid_SelectionChanged;

        Load += GuestsForm_Load;
    }

    private async void GuestsForm_Load(object? sender, EventArgs e)
    {
        await LoadGuests();
    }

    private async Task LoadGuests()
    {
        try
        {
            _guestsSource.DataSource = await _guestRepository.GetAllAsync();
            guestsGrid.Columns["GuestId"].Visible = false;
            statusLabel.Text = "Guests: " + guestsGrid.Rows.Count;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private Guest? SelectedGuest
    {
        get
        {
            if (guestsGrid.CurrentRow == null)
                return null;

            return guestsGrid.CurrentRow.DataBoundItem as Guest;
        }
    }

    private void GuestsGrid_SelectionChanged(object? sender, EventArgs e)
    {
        Guest? guest = SelectedGuest;
        if (guest == null)
            return;

        nameBox.Text = guest.FullName;
        phoneBox.Text = guest.PhoneNumber;
        emailBox.Text = guest.Email;
    }

    private Guest ReadGuest(int guestId = 0)
    {
        if (string.IsNullOrWhiteSpace(nameBox.Text))
            throw new ArgumentException("Enter the guest's full name.");

        if (string.IsNullOrWhiteSpace(phoneBox.Text))
            throw new ArgumentException("Enter the guest's phone number.");

        return new Guest(nameBox.Text.Trim(), phoneBox.Text.Trim(), emailBox.Text.Trim(), guestId);
    }

    private async void AddButton_Click(object? sender, EventArgs e)
    {
        try
        {
            await _guestRepository.AddAsync(ReadGuest());
            ClearFields();
            await LoadGuests();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Could not add guest", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private async void UpdateButton_Click(object? sender, EventArgs e)
    {
        Guest? selected = SelectedGuest;
        if (selected == null)
        {
            MessageBox.Show("Select a guest first.");
            return;
        }

        try
        {
            await _guestRepository.UpdateAsync(ReadGuest(selected.GuestId));
            await LoadGuests();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Could not update guest", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private async void DeleteButton_Click(object? sender, EventArgs e)
    {
        Guest? selected = SelectedGuest;
        if (selected == null)
            return;

        DialogResult answer = MessageBox.Show(
            "Delete " + selected.FullName + "?",
            "Confirm deletion",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (answer != DialogResult.Yes)
            return;

        try
        {
            await _guestRepository.DeleteAsync(selected.GuestId);
            ClearFields();
            await LoadGuests();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Could not delete guest", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ClearButton_Click(object? sender, EventArgs e)
    {
        ClearFields();
        guestsGrid.ClearSelection();
    }

    private void ClearFields()
    {
        nameBox.Clear();
        phoneBox.Clear();
        emailBox.Clear();
    }
}