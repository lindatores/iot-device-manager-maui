using IotDeviceManager.MAUI.ViewModels;

namespace IotDeviceManager.MAUI.Views;

public partial class DeviceListView : ContentView
{
    public DeviceListView()
    {
        InitializeComponent();
        // The BindingContext is set in XAML via ContentView.BindingContext for design time support
        // For runtime, it's typically provided by DI or parent ViewModel if it's part of a larger View.
        // If this view is directly navigated to, then it needs to be resolved by MAUI DI.
    }
}