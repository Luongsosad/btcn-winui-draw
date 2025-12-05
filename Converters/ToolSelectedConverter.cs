using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using System;

namespace BTCN.Converters
{
    /// <summary>
    /// Converter to highlight selected tool button
    /// </summary>
    public class ToolSelectedConverter : IValueConverter
    {
        public object? Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is string currentTool && parameter is string toolName)
            {
                if (currentTool == toolName)
                {
                    // Selected - use accent color
                    return Application.Current.Resources["AccentFillColorDefaultBrush"] as Brush;
                }
            }
            
            // Not selected - transparent
            return new SolidColorBrush(Windows.UI.Color.FromArgb(0, 0, 0, 0));
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
}
