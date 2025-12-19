using System;
using System.Globalization;
using System.Windows.Data;

namespace VoitureSaada.Monitoring.Converters
{
    public class PathToImageConverter : IValueConverter
    {
        private const string BaseUrl = "http://localhost:5086/images/";

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string path && !string.IsNullOrWhiteSpace(path))
            {
                if (path.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                {
                    return path;
                }
                // Determine if it's a local absolute path (from file picker) or relative
                if (System.IO.Path.IsPathRooted(path))
                {
                    return path;
                }
                return BaseUrl + path;
            }
            return null; // or a default image placeholder
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
