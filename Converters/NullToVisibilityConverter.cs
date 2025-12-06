using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;
using System;

namespace BTCN.Converters
{
    public class NullToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            bool isVisible = value != null;
            
            // Check for invert parameter
            if (parameter is string param && param.ToLower() == "invert")
            {
                isVisible = !isVisible;
            }
            
            return isVisible ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
}
