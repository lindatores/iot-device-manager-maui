using IotDeviceManager.MAUI.ViewModels;

namespace IotDeviceManager.MAUI.Views;

public partial class DeviceDetailView : ContentPage
{
    public DeviceDetailView(DeviceDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    // Optional: Override OnDisappearing to stop telemetry when navigating away
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        if (BindingContext is DeviceDetailViewModel viewModel)
        {
            _ = viewModel.StopTelemetryMonitoringCommand.ExecuteAsync(null);
        }
    }
}