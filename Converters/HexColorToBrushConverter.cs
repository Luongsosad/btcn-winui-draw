using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using System;

namespace BTCN.Converters
{
    /// <summary>
    /// Converts hex color string to SolidColorBrush
    /// </summary>
    public class HexColorToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            try
            {
                if (value is string colorHex && !string.IsNullOrWhiteSpace(colorHex))
                {
                    // Remove # if present
                    colorHex = colorHex.TrimStart('#');
                    
                    byte a = 255;
                    byte r, g, b;

                    if (colorHex.Length == 6)
                    {
                        r = System.Convert.ToByte(colorHex.Substring(0, 2), 16);
                        g = System.Convert.ToByte(colorHex.Substring(2, 2), 16);
                        b = System.Convert.ToByte(colorHex.Substring(4, 2), 16);
                    }
                    else if (colorHex.Length == 8)
                    {
                        a = System.Convert.ToByte(colorHex.Substring(0, 2), 16);
                        r = System.Convert.ToByte(colorHex.Substring(2, 2), 16);
                        g = System.Convert.ToByte(colorHex.Substring(4, 2), 16);
                        b = System.Convert.ToByte(colorHex.Substring(6, 2), 16);
                    }
                    else
                    {
                        return new SolidColorBrush(Windows.UI.Color.FromArgb(255, 0, 0, 0));
                    }

                    return new SolidColorBrush(Windows.UI.Color.FromArgb(a, r, g, b));
                }
                
                return new SolidColorBrush(Windows.UI.Color.FromArgb(255, 0, 0, 0));
            }
            catch
            {
                return new SolidColorBrush(Windows.UI.Color.FromArgb(255, 0, 0, 0));
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
}
