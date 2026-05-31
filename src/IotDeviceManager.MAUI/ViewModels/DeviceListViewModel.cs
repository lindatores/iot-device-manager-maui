using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IotDeviceManager.MAUI.Models;
using IotDeviceManager.MAUI.Services;
using IotDeviceManager.MAUI.Views;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Linq;

namespace IotDeviceManager.MAUI.ViewModels
{
    /// <summary>
    /// ViewModel for displaying a list of IoT devices.
    /// </summary>
    public partial class DeviceListViewModel : ObservableObject
    {
        private readonly IIoTDeviceService _deviceService;

        [ObservableProperty]
        private ObservableCollection<IoTDevice> devices;

        [ObservableProperty]
        private bool isBusy;

        [ObservableProperty]
        private string searchText;

        public DeviceListViewModel(IIoTDeviceService deviceService)
        {
            _deviceService = deviceService;
            Devices = new ObservableCollection<IoTDevice>();
            _ = LoadDevicesAsync(); // Load devices on startup
        }

        /// <summary>
        /// Loads the list of IoT devices from the service.
        /// </summary>
        [RelayCommand]
        private async Task LoadDevicesAsync()
        {
            if (IsBusy) return;

            IsBusy = true;
            try
            {
                var loadedDevices = await _deviceService.GetDevicesAsync();
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    Devices.Clear();
                    foreach (var device in loadedDevices)
                    {
                        Devices.Add(device);
                    }
                });
            }
            finally
            {
                IsBusy = false;
            }
        }

        /// <summary>
        /// Command to navigate to the detail page of a selected device.
        /// </summary>
        [RelayCommand]
        private async Task GoToDeviceDetailsAsync(IoTDevice device)
        {
            if (device == null) return;

            // Example of navigation. In a real app, use a proper navigation service.
            // Assuming MainPage is a NavigationPage, we can push a new page.
            // Passing the device ID for the detail page to load its own data.
            await Shell.Current.GoToAsync($"{nameof(DeviceDetailView)}?DeviceId={device.Id}");
        }

        /// <summary>
        /// Filters devices based on search text.
        /// </summary>
        partial void OnSearchTextChanging(string value)
        {
            // Reload or filter devices based on search text
            // For simplicity, we'll re-load from the original source and filter
            // For performance, debounce this or filter the existing collection.
            _ = FilterDevicesAsync(value);
        }

        private async Task FilterDevicesAsync(string filter)
        {
            if (IsBusy) return;

            IsBusy = true;
            try
            {
                var allDevices = await _deviceService.GetDevicesAsync();
                var filteredDevices = string.IsNullOrWhiteSpace(filter)
                    ? allDevices
                    : allDevices.Where(d => d.Name.Contains(filter, System.StringComparison.OrdinalIgnoreCase) ||
                                            d.Type.Contains(filter, System.StringComparison.OrdinalIgnoreCase) ||
                                            d.Status.Contains(filter, System.StringComparison.OrdinalIgnoreCase) ||
                                            d.Location.Contains(filter, System.StringComparison.OrdinalIgnoreCase));

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    Devices.Clear();
                    foreach (var device in filteredDevices)
                    {
                        Devices.Add(device);
                    }
                });
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}