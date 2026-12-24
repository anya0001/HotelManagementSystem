namespace HotelManagementSystem;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        HotelData.Load();
        Application.Run(new MainForm());
    }
}
