using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace IotDeviceManager.MAUI.Models
{
    /// <summary>
    /// Represents an IoT device with its properties.
    /// </summary>
    public partial class IoTDevice : ObservableObject
    {
        [ObservableProperty]
        private string id;

        [ObservableProperty]
        private string name;

        [ObservableProperty]
        private string type; // e.g., "Sensor", "Actuator", "Gateway"

        [ObservableProperty]
        private string status; // e.g., "Online", "Offline", "Error"

        [ObservableProperty]
        private string location; // e.g., "Living Room", "Warehouse A"

        [ObservableProperty]
        private DateTime lastSeen;

        public IoTDevice(string id, string name, string type, string status, string location)
        {
            Id = id;
            Name = name;
            Type = type;
            Status = status;
            Location = location;
            LastSeen = DateTime.Now; // Default to now
        }
    }
}