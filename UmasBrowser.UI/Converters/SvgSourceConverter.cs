using System;
using System.Globalization;
using System.Windows.Data;
using UmasBrowser.UI.Enums;

namespace UmasBrowser.UI.Converters
{
    public class SvgSourceConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length == 2 && values[0] is string path && values[1] is SupportedImageExtensions ext)
            {
                return ext == SupportedImageExtensions.Svg ? path : string.Empty;
            }
            return string.Empty;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}