using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using IotDeviceManager.MAUI.Models;

namespace IotDeviceManager.MAUI.Services
{
    /// <summary>
    /// A mock implementation of the IIoTDeviceService for demonstration purposes.
    /// In a real application, this would interact with an actual IoT platform API.
    /// </summary>
    public class IoTDeviceService : IIoTDeviceService
    {
        private readonly ObservableCollection<IoTDevice> _devices;

        public IoTDeviceService()
        {
            _devices = new ObservableCollection<IoTDevice>
            {
                new IoTDevice("device001", "Living Room Temp Sensor", "Temperature Sensor", "Online", "Living Room"),
                new IoTDevice("device002", "Bedroom Light", "Light Actuator", "Online", "Bedroom"),
                new IoTDevice("device003", "Front Door Lock", "Smart Lock", "Offline", "Main Entrance"),
                new IoTDevice("device004", "Office Motion Sensor", "Motion Sensor", "Online", "Office"),
                new IoTDevice("device005", "Kitchen Outlet", "Smart Plug", "Online", "Kitchen")
            };
        }

        /// <inheritdoc/>
        public Task<IEnumerable<IoTDevice>> GetDevicesAsync()
        {
            // Simulate network delay
            return Task.FromResult<IEnumerable<IoTDevice>>(_devices);
        }

        /// <inheritdoc/>
        public Task<IoTDevice> GetDeviceByIdAsync(string deviceId)
        {
            var device = _devices.FirstOrDefault(d => d.Id == deviceId);
            return Task.FromResult(device);
        }

        /// <inheritdoc/>
        public Task<bool> SendCommandAsync(string deviceId, string command, object payload)
        {
            var device = _devices.FirstOrDefault(d => d.Id == deviceId);
            if (device == null)
            {
                Console.WriteLine($"Device with ID {deviceId} not found.");
                return Task.FromResult(false);
            }

            Console.WriteLine($"Sending command '{command}' with payload '{payload}' to device '{device.Name}' ({deviceId})");
            // In a real scenario, integrate with IoT Hub, MQTT broker, etc.
            return Task.FromResult(true);
        }

        /// <inheritdoc/>
        public Task<bool> UpdateDeviceStatusAsync(string deviceId, string status)
        {
            var device = _devices.FirstOrDefault(d => d.Id == deviceId);
            if (device != null)
            {
                device.Status = status;
                device.LastSeen = DateTime.Now; // Update last seen on status change
                Console.WriteLine($"Device '{device.Name}' ({deviceId}) status updated to '{status}'.");
                return Task.FromResult(true);
            }
            Console.WriteLine($"Device with ID {deviceId} not found for status update.");
            return Task.FromResult(false);
        }
    }
}