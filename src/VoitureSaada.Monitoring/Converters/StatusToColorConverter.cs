using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace VoitureSaada.Monitoring.Converters
{
    /// <summary>
    /// Converts car status to a colored brush for visual indicators.
    /// </summary>
    public class StatusToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string status = value?.ToString() ?? "";
            
            return status.ToLower() switch
            {
                "available" => Application.Current.Resources["SuccessBrush"] as SolidColorBrush 
                               ?? new SolidColorBrush(Color.FromRgb(0x3F, 0xB9, 0x50)),
                "rented" => Application.Current.Resources["WarningBrush"] as SolidColorBrush 
                            ?? new SolidColorBrush(Color.FromRgb(0xD2, 0x99, 0x22)),
                "maintenance" => Application.Current.Resources["ErrorBrush"] as SolidColorBrush 
                                 ?? new SolidColorBrush(Color.FromRgb(0xF8, 0x51, 0x49)),
                _ => Application.Current.Resources["TextSecondaryBrush"] as SolidColorBrush 
                     ?? new SolidColorBrush(Color.FromRgb(0x8B, 0x94, 0x9E))
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Converts car status to a background color for status badges.
    /// </summary>
    public class StatusToBackgroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string status = value?.ToString() ?? "";
            
            return status.ToLower() switch
            {
                "available" => new SolidColorBrush(Color.FromArgb(0x20, 0x3F, 0xB9, 0x50)),
                "rented" => new SolidColorBrush(Color.FromArgb(0x20, 0xD2, 0x99, 0x22)),
                "maintenance" => new SolidColorBrush(Color.FromArgb(0x20, 0xF8, 0x51, 0x49)),
                _ => new SolidColorBrush(Colors.Transparent)
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
