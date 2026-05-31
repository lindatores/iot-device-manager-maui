using System;
using System.Globalization;

namespace IotDeviceManager.MAUI.Helpers
{
    /// <summary>
    /// Inverts a boolean value. Useful for showing/hiding elements based on inverse conditions.
    /// </summary>
    public class InverseBooleanConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool booleanValue)
            {
                return !booleanValue;
            }
            return false; // Default to false if not a boolean
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool booleanValue)
            {
                return !booleanValue;
            }
            return false;
        }
    }
}