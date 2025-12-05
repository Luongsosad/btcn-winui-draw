using Microsoft.UI.Xaml.Data;
using System;

namespace BTCN.Converters
{
    /// <summary>
    /// Converts boolean values to Visibility enum values
    /// </summary>
    public class BoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is bool boolValue)
            {
                bool invert = parameter is string param && param == "Invert";
                bool result = invert ? !boolValue : boolValue;
                return result ? Microsoft.UI.Xaml.Visibility.Visible : Microsoft.UI.Xaml.Visibility.Collapsed;
            }
            return Microsoft.UI.Xaml.Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
}
