using System.Collections.Generic;
using System.Threading.Tasks;
using IotDeviceManager.MAUI.Models;

namespace IotDeviceManager.MAUI.Services
{
    /// <summary>
    /// Interface for retrieving telemetry data from IoT devices.
    /// </summary>
    public interface ITelemetryService
    {
        Task<IEnumerable<TelemetryData>> GetTelemetryForDeviceAsync(string deviceId, int count = 10);
        Task StartMonitoringTelemetry(string deviceId, Action<TelemetryData> onDataReceived);
        Task StopMonitoringTelemetry(string deviceId);
    }
}