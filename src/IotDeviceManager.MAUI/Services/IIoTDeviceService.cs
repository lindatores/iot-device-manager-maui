using System.Collections.Generic;
using System.Threading.Tasks;
using IotDeviceManager.MAUI.Models;

namespace IotDeviceManager.MAUI.Services
{
    /// <summary>
    /// Interface for managing IoT devices.
    /// </summary>
    public interface IIoTDeviceService
    {
        Task<IEnumerable<IoTDevice>> GetDevicesAsync();
        Task<IoTDevice> GetDeviceByIdAsync(string deviceId);
        Task<bool> SendCommandAsync(string deviceId, string command, object payload);
        Task<bool> UpdateDeviceStatusAsync(string deviceId, string status);
    }
}