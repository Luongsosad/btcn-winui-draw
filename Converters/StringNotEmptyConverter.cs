using Microsoft.UI.Xaml.Data;
using System;

namespace BTCN.Converters
{
    /// <summary>
    /// Converts a string to boolean (true if not empty)
    /// </summary>
    public class StringNotEmptyConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            return !string.IsNullOrWhiteSpace(value as string);
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
}
