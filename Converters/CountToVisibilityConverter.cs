using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;
using System;

namespace BTCN.Converters
{
    /// <summary>
    /// Converts a count to visibility (0 = Collapsed, >0 = Visible or vice versa with parameter)
    /// </summary>
    public class CountToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is int count)
            {
                bool inverse = parameter?.ToString()?.Equals("Inverse", StringComparison.OrdinalIgnoreCase) == true;
                
                if (inverse)
                {
                    return count == 0 ? Visibility.Visible : Visibility.Collapsed;
                }
                else
                {
                    return count > 0 ? Visibility.Visible : Visibility.Collapsed;
                }
            }

            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
}
