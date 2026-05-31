namespace IotDeviceManager.MAUI;

public partial class App : Application
{
    public App(MainPage mainPage)
    {
        InitializeComponent();

        // Set the main page of the application
        // This could be a Shell for more complex navigation
        MainPage = new NavigationPage(mainPage);
    }
}