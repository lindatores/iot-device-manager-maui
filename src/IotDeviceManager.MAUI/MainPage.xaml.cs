using IotDeviceManager.MAUI.ViewModels;

namespace IotDeviceManager.MAUI;

public partial class MainPage : ContentPage
{
    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}