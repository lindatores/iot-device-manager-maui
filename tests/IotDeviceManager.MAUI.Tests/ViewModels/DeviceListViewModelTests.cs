using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using IotDeviceManager.MAUI.Models;
using IotDeviceManager.MAUI.Services;
using IotDeviceManager.MAUI.ViewModels;
using Microsoft.Maui.Controls; // Required for MainThread.BeginInvokeOnMainThread (needs to be mocked or handled)

namespace IotDeviceManager.MAUI.Tests.ViewModels
{
    [TestClass]
    public class DeviceListViewModelTests
    {
        private Mock<IIoTDeviceService> _mockDeviceService;
        private DeviceListViewModel _viewModel;

        [TestInitialize]
        public void Setup()
        {
            _mockDeviceService = new Mock<IIoTDeviceService>();
            // Set up MainThread for unit tests (MAUI specific)
            // In a real test setup, you might use a test host or mock MAUI specifics more thoroughly.
            // For simplicity here, we assume MainThread context is not strictly needed for this simple test.
            // For UI-related updates, a proper UI thread context or a mock IDispatcher would be needed.
            Microsoft.Maui.Controls.Compatibility.
                Device.
                PlatformServices = new Microsoft.Maui.Controls.Compatibility.
                TestingPlatformServices();


            _viewModel = new DeviceListViewModel(_mockDeviceService.Object);
        }

        [TestMethod]
        public async Task LoadDevicesCommand_ShouldPopulateDevices()
        {
            // Arrange
            var mockDevices = new List<IoTDevice>
            {
                new IoTDevice("id1", "Device A", "Sensor", "Online", "Lab"),
                new IoTDevice("id2", "Device B", "Actuator", "Offline", "Warehouse")
            };
            _mockDeviceService.Setup(s => s.GetDevicesAsync()).ReturnsAsync(mockDevices);

            // Act
            await _viewModel.LoadDevicesCommand.ExecuteAsync(null);

            // Assert
            Assert.IsFalse(_viewModel.IsBusy);
            Assert.AreEqual(2, _viewModel.Devices.Count);
            Assert.AreEqual("Device A", _viewModel.Devices[0].Name);
            Assert.AreEqual("Device B", _viewModel.Devices[1].Name);
        }

        [TestMethod]
        public async Task LoadDevicesCommand_ShouldSetIsBusyCorrectly()
        {
            // Arrange
            _mockDeviceService.Setup(s => s.GetDevicesAsync()).Returns(async () =>
            {
                await Task.Delay(100); // Simulate async work
                return new List<IoTDevice>();
            });

            // Act
            var loadTask = _viewModel.LoadDevicesCommand.ExecuteAsync(null);

            // Assert initial state
            Assert.IsTrue(_viewModel.IsBusy);

            await loadTask;

            // Assert final state
            Assert.IsFalse(_viewModel.IsBusy);
        }

        [TestMethod]
        public async Task SearchText_ShouldFilterDevices()
        {
            // Arrange
            var mockDevices = new List<IoTDevice>
            {
                new IoTDevice("id1", "Temperature Sensor", "Sensor", "Online", "Living Room"),
                new IoTDevice("id2", "Light Actuator", "Actuator", "Offline", "Bedroom"),
                new IoTDevice("id3", "Humidity Sensor", "Sensor", "Online", "Bathroom")
            };
            _mockDeviceService.Setup(s => s.GetDevicesAsync()).ReturnsAsync(mockDevices);

            // Load initial devices
            await _viewModel.LoadDevicesCommand.ExecuteAsync(null);
            Assert.AreEqual(3, _viewModel.Devices.Count);

            // Act - Search for "Sensor"
            _viewModel.SearchText = "Sensor";
            await Task.Delay(50); // Give time for OnSearchTextChanging to trigger filter

            // Assert
            Assert.AreEqual(2, _viewModel.Devices.Count);
            Assert.IsTrue(_viewModel.Devices.Any(d => d.Name == "Temperature Sensor"));
            Assert.IsTrue(_viewModel.Devices.Any(d => d.Name == "Humidity Sensor"));
        }

        // A dummy testing platform services class to allow MainThread usage in tests.
        // In a more robust test setup, you might mock IDispatcher directly.
        private class TestingPlatformServices : Microsoft.Maui.Controls.Compatibility.IPlatformServices
        {
            public Size Get = (d) => new Size(0,0);
            public OSAppTheme RequestedTheme => OSAppTheme.Unspecified;

            public bool IsClippedToSafeArea => false;

            public Thickness SafeAreaInsets => new Thickness(0,0,0,0);

            public bool IsInvokeRequired => false;

            public string RuntimeVersion => "1.0";

            public string GetHash(string input) => string.Empty;

            public string GetMD5Hash(string input) => string.Empty;

            public double GetNamedSize(NamedSize size, Type targetElementType, bool useOldActions) => 0;

            public Color GetNamedColor(string name) => Colors.Black;

            public void BeginInvokeOnMainThread(Action action) => action?.Invoke();

            public Ticker CreateTicker() => null;

            public void StartTimer(TimeSpan interval, Func<bool> callback) { }
        }
    }
}