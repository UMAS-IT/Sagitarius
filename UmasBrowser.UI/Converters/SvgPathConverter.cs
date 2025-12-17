using System;
using System.Globalization;
using System.Windows.Data;
using UmasBrowser.UI.Entities;
using UmasBrowser.UI.Enums;

namespace UmasBrowser.UI.Converters
{
    public class SvgPathConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is CompanyApp app)
            {
                return app.IconExtension == SupportedImageExtensions.Svg ? app.IconPath : string.Empty;
            }
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}