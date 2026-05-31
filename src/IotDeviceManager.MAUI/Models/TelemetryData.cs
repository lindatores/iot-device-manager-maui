using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace IotDeviceManager.MAUI.Models
{
    /// <summary>
    /// Represents telemetry data received from an IoT device.
    /// </summary>
    public partial class TelemetryData : ObservableObject
    {
        [ObservableProperty]
        private string deviceId;

        [ObservableProperty]
        private string sensorType; // e.g., "Temperature", "Humidity", "Pressure"

        [ObservableProperty]
        private double value;

        [ObservableProperty]
        private string unit; // e.g., "°C", "%", "Pa"

        [ObservableProperty]
        private DateTime timestamp;

        public TelemetryData(string deviceId, string sensorType, double value, string unit, DateTime timestamp)
        {
            DeviceId = deviceId;
            SensorType = sensorType;
            Value = value;
            Unit = unit;
            Timestamp = timestamp;
        }
    }
}