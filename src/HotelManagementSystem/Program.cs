using HotelManagementSystem.Data;

namespace HotelManagementSystem;

internal static class Program
{
    [STAThread]
    private static async Task Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            await DatabaseInitializer.InitializeAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "The database could not be prepared.\n\n" + ex.Message,
                "Database setup error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        Application.Run(new MainForm());
    }
}
