using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using IotDeviceManager.MAUI.Models;

namespace IotDeviceManager.MAUI.Services
{
    /// <summary>
    /// A mock implementation of the ITelemetryService for demonstration purposes.
    /// In a real application, this would subscribe to an IoT message broker (e.g., MQTT).
    /// </summary>
    public class TelemetryService : ITelemetryService
    {
        private readonly Dictionary<string, List<TelemetryData>> _mockTelemetryData;
        private readonly Random _random = new Random();
        private CancellationTokenSource _cancellationTokenSource;

        public TelemetryService()
        {
            _mockTelemetryData = new Dictionary<string, List<TelemetryData>>();
            // Pre-populate some mock data
            AddMockTelemetry("device001", "Temperature", 22.5, "°C", 10);
            AddMockTelemetry("device001", "Humidity", 60.2, "%", 10);
            AddMockTelemetry("device004", "Motion", 0, "", 10); // 0 for no motion, 1 for motion detected
        }

        private void AddMockTelemetry(string deviceId, string sensorType, double baseValue, string unit, int count)
        {
            if (!_mockTelemetryData.ContainsKey(deviceId))
            {
                _mockTelemetryData[deviceId] = new List<TelemetryData>();
            }

            for (int i = 0; i < count; i++)
            {
                double value = baseValue + (_random.NextDouble() * 2 - 1); // Fluctuate by +/- 1
                if (sensorType == "Motion") value = _random.Next(0, 2); // Binary for motion
                _mockTelemetryData[deviceId].Add(new TelemetryData(deviceId, sensorType, value, unit, DateTime.Now.AddMinutes(-i)));
            }
        }

        /// <inheritdoc/>
        public Task<IEnumerable<TelemetryData>> GetTelemetryForDeviceAsync(string deviceId, int count = 10)
        {
            if (_mockTelemetryData.TryGetValue(deviceId, out var data))
            {
                return Task.FromResult<IEnumerable<TelemetryData>>(data.OrderByDescending(t => t.Timestamp).Take(count));
            }
            return Task.FromResult<IEnumerable<TelemetryData>>(new List<TelemetryData>());
        }

        /// <inheritdoc/>
        public Task StartMonitoringTelemetry(string deviceId, Action<TelemetryData> onDataReceived)
        {
            if (_cancellationTokenSource != null)
            {
                _cancellationTokenSource.Cancel();
                _cancellationTokenSource.Dispose();
            }

            _cancellationTokenSource = new CancellationTokenSource();
            _ = Task.Run(async () =>
            {
                while (!_cancellationTokenSource.Token.IsCancellationRequested)
                {
                    await Task.Delay(_random.Next(2000, 5000), _cancellationTokenSource.Token); // Simulate data arriving every 2-5 seconds

                    if (_cancellationTokenSource.Token.IsCancellationRequested) break;

                    if (_mockTelemetryData.TryGetValue(deviceId, out var existingData))
                    {
                        // Simulate new data based on existing types for the device
                        foreach (var telemetryType in existingData.Select(d => new { d.SensorType, d.Unit }).Distinct())
                        {
                            double newValue;
                            if (telemetryType.SensorType == "Motion")
                            {
                                newValue = _random.Next(0, 2);
                            }
                            else
                            {
                                // Take last value, add some random noise
                                var lastValue = existingData.Where(d => d.SensorType == telemetryType.SensorType).OrderByDescending(d => d.Timestamp).FirstOrDefault()?.Value ?? 0;
                                newValue = lastValue + (_random.NextDouble() * 2 - 1); // fluctuate by +/- 1
                            }

                            var newTelemetry = new TelemetryData(deviceId, telemetryType.SensorType, newValue, telemetryType.Unit, DateTime.Now);
                            onDataReceived?.Invoke(newTelemetry);
                            // For mock, also add to our internal list
                            _mockTelemetryData[deviceId].Add(newTelemetry);
                            if (_mockTelemetryData[deviceId].Count > 100) // Keep list reasonable size
                            {
                                _mockTelemetryData[deviceId] = _mockTelemetryData[deviceId].OrderByDescending(t => t.Timestamp).Take(50).ToList();
                            }
                        }
                    }
                }
            }, _cancellationTokenSource.Token);

            return Task.CompletedTask;
        }

        /// <inheritdoc/>
        public Task StopMonitoringTelemetry(string deviceId)
        {
            _cancellationTokenSource?.Cancel();
            _cancellationTokenSource?.Dispose();
            _cancellationTokenSource = null;
            return Task.CompletedTask;
        }
    }
}