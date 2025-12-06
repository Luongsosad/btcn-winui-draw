using Microsoft.UI.Xaml.Data;
using System;

namespace BTCN.Converters
{
    public class ShapeCountConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is int count)
            {
                return count == 0 ? "Empty" : count == 1 ? "1 shape" : $"{count} shapes";
            }
            return "Empty";
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
}
