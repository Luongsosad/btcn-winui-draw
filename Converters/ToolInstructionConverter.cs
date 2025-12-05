using Microsoft.UI.Xaml.Data;
using System;

namespace BTCN.Converters
{
    /// <summary>
    /// Converter to show tool usage instructions
    /// </summary>
    public class ToolInstructionConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            if (value is string tool)
            {
                return tool switch
                {
                    "Select" => "?? Click to select shapes",
                    "Line" => "?? Click and drag to draw a line",
                    "Rectangle" => "?? Click and drag to draw a rectangle",
                    "Circle" => "?? Click and drag to draw a circle",
                    "Oval" => "?? Click and drag to draw an oval",
                    "Triangle" => "?? Click 3 points to draw a triangle",
                    "Polygon" => "?? Click to add points • Right-click or Enter to finish",
                    _ => ""
                };
            }
            return "";
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
}
