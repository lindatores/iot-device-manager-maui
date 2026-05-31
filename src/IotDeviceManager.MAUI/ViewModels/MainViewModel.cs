using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IotDeviceManager.MAUI.Services;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using IotDeviceManager.MAUI.Models;

namespace IotDeviceManager.MAUI.ViewModels
{
    /// <summary>
    /// ViewModel for the Main Page, coordinating overall application state.
    /// </summary>
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private string pageTitle = "IoT Device Manager";

        // Commands can be added here for global actions, e.g., refreshing all devices.
        // Example: [RelayCommand] private async Task RefreshAllDevicesAsync() { /* ... */ }

        public MainViewModel()
        {
            // Constructor logic, if any.
        }
    }
}