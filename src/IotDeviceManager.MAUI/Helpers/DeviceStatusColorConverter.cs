using System;
using System.Globalization;
using Microsoft.Maui.Graphics;

namespace IotDeviceManager.MAUI.Helpers
{
    /// <summary>
    /// Converts device status strings to appropriate colors.
    /// </summary>
    public class DeviceStatusColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string status)
            {
                return status.ToLowerInvariant() switch
                {
                    "online" => Application.Current.Resources.TryGetValue("OnlineColor", out var onlineColor) ? (Color)onlineColor : Colors.Green,
                    "offline" => Application.Current.Resources.TryGetValue("OfflineColor", out var offlineColor) ? (Color)offlineColor : Colors.Red,
                    "error" => Application.Current.Resources.TryGetValue("ErrorColor", out var errorColor) ? (Color)errorColor : Colors.Orange,
                    _ => Colors.Gray, // Default color for unknown status
                };
            }
            return Colors.Gray;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}