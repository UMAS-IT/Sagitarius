using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using UmasBrowser.UI.Enums;

namespace UmasBrowser.UI.Converters
{
    public class NotIsSvgConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is SupportedImageExtensions extension)
            {
                return extension != SupportedImageExtensions.Svg ? Visibility.Visible : Visibility.Collapsed;
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}