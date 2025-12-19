using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace VoitureSaada.Monitoring.Converters
{
    public class IconConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string iconKey)
            {
                // Try to find the resource with the key "Icon_" + key
                // or just the key itself if it starts with Icon_
                string resourceKey = iconKey.StartsWith("Icon_") ? iconKey : "Icon_" + iconKey;
                
                try
                {
                    var resource = Application.Current.FindResource(resourceKey);
                    if (resource is Geometry geometry)
                    {
                        return geometry;
                    }
                }
                catch
                {
                    // Fallback or ignore
                }
            }
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
