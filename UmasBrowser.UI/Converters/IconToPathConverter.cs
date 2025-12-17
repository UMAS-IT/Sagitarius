using System;
using System.Globalization;
using System.Windows.Data;
using UmasBrowser.UI.Enums;
using UmasBrowser.UI.Helpers;

namespace UmasBrowser.UI.Converters
{
    public class IconToPathConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string iconName && !string.IsNullOrEmpty(iconName) && iconName.Contains('.'))
            {
                return $"\\\\192.168.1.248\\umas\\IT\\ProgramLogos\\{iconName}";
            }

            return Constants.DefaultIconPath; // default
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
