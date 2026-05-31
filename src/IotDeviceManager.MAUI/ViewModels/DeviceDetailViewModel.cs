using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IotDeviceManager.MAUI.Models;
using IotDeviceManager.MAUI.Services;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Linq;

namespace IotDeviceManager.MAUI.ViewModels
{
    /// <summary>
    /// ViewModel for displaying details and managing a single IoT device.
    /// Uses `[QueryProperty]` to receive the DeviceId from navigation.
    /// </summary>
    [QueryProperty(nameof(DeviceId), nameof(DeviceId))]
    public partial class DeviceDetailViewModel : ObservableObject
    {
        private readonly IIoTDeviceService _deviceService;
        private readonly ITelemetryService _telemetryService;

        [ObservableProperty]
        private IoTDevice device;

        [ObservableProperty]
        private ObservableCollection<TelemetryData> telemetryData;

        [ObservableProperty]
        private bool isBusy;

        // Property to receive the device ID via navigation
        private string deviceId;
        public string DeviceId
        {
            get => deviceId;
            set
            {
                SetProperty(ref deviceId, value);
                _ = LoadDeviceDetailsAsync(value); // Load details when ID is set
            }
        }

        public DeviceDetailViewModel(IIoTDeviceService deviceService, ITelemetryService telemetryService)
        {
            _deviceService = deviceService;
            _telemetryService = telemetryService;
            TelemetryData = new ObservableCollection<TelemetryData>();
        }

        /// <summary>
        /// Loads the details of the specified IoT device.
        /// </summary>
        private async Task LoadDeviceDetailsAsync(string deviceId)
        {
            if (string.IsNullOrEmpty(deviceId) || IsBusy) return;

            IsBusy = true;
            try
            {
                Device = await _deviceService.GetDeviceByIdAsync(deviceId);
                if (Device != null)
                {
                    await LoadTelemetryAsync();
                    await StartTelemetryMonitoringAsync();
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        /// <summary>
        /// Loads historical telemetry data for the device.
        /// </summary>
        [RelayCommand]
        private async Task LoadTelemetryAsync()
        {
            if (Device == null) return;

            IsBusy = true;
            try
            {
                var data = await _telemetryService.GetTelemetryForDeviceAsync(Device.Id);
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    TelemetryData.Clear();
                    foreach (var item in data.OrderByDescending(t => t.Timestamp))
                    {
                        TelemetryData.Add(item);
                    }
                });
            }
            finally
            {
                IsBusy = false;
            }
        }

        /// <summary>
        /// Starts real-time telemetry monitoring for the device.
        /// </summary>
        [RelayCommand]
        private async Task StartTelemetryMonitoringAsync()
        {
            if (Device == null) return;

            // Stop any existing monitoring before starting a new one
            await _telemetryService.StopMonitoringTelemetry(Device.Id);

            await _telemetryService.StartMonitoringTelemetry(Device.Id, (data) =>
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    TelemetryData.Insert(0, data); // Add new data to the top
                    while (TelemetryData.Count > 50) // Keep telemetry list to a manageable size
                    {
                        TelemetryData.RemoveAt(TelemetryData.Count - 1);
                    }
                });
            });
        }

        /// <summary>
        /// Stops real-time telemetry monitoring.
        /// </summary>
        [RelayCommand]
        private async Task StopTelemetryMonitoringAsync()
        {
            if (Device == null) return;
            await _telemetryService.StopMonitoringTelemetry(Device.Id);
        }

        /// <summary>
        /// Sends a mock command to the device (e.g., toggle status).
        /// </summary>
        [RelayCommand]
        private async Task ToggleDeviceStatusAsync()
        {
            if (Device == null || IsBusy) return;

            IsBusy = true;
            try
            {
                string newStatus = Device.Status == "Online" ? "Offline" : "Online";
                bool success = await _deviceService.UpdateDeviceStatusAsync(Device.Id, newStatus);
                if (success)
                {
                    // Update the local observable property to reflect the change
                    Device.Status = newStatus;
                    // For a real app, this would be an async response from device/cloud
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        // Cleanup when the view model is no longer active
        ~DeviceDetailViewModel()
        {
            _ = StopTelemetryMonitoringAsync();
        }
    }
}