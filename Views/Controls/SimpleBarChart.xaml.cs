using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using System;
using System.Collections.Generic;
using System.Linq;
using Windows.UI;

namespace BTCN.Views.Controls
{
    public sealed partial class SimpleBarChart : UserControl
    {
        private List<ChartDataItem> _data = new();
        private readonly List<Color> _colors = new()
        {
            Color.FromArgb(255, 30, 144, 255),    // DodgerBlue
            Color.FromArgb(255, 60, 179, 113),    // MediumSeaGreen
            Color.FromArgb(255, 255, 165, 0),     // Orange
            Color.FromArgb(255, 147, 112, 219),   // MediumPurple
            Color.FromArgb(255, 220, 20, 60),     // Crimson
            Color.FromArgb(255, 0, 206, 209),     // DarkTurquoise
            Color.FromArgb(255, 255, 215, 0),     // Gold
            Color.FromArgb(255, 240, 128, 128)    // LightCoral
        };

        public SimpleBarChart()
        {
            InitializeComponent();
        }

        public void SetData(List<ChartDataItem> data)
        {
            _data = data ?? new List<ChartDataItem>();
            DrawChart();
        }

        private void ChartCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (_data?.Any() == true)
            {
                DrawChart();
            }
        }

        private void DrawChart()
        {
            ChartCanvas.Children.Clear();
            LegendItems.Items.Clear();

            if (_data == null || !_data.Any())
            {
                return;
            }

            double canvasWidth = ChartCanvas.ActualWidth;
            double canvasHeight = ChartCanvas.ActualHeight;

            if (canvasWidth <= 0 || canvasHeight <= 0)
            {
                return;
            }

            double maxValue = _data.Max(d => d.Value);
            if (maxValue <= 0)
            {
                return;
            }

            int barCount = _data.Count;
            double barWidth = (canvasWidth - (barCount + 1) * 20) / barCount; // 20px spacing
            double heightScale = (canvasHeight - 40) / maxValue; // Leave 40px for labels

            for (int i = 0; i < _data.Count; i++)
            {
                var item = _data[i];
                var color = _colors[i % _colors.Count];

                // Calculate bar position and size
                double left = 20 + i * (barWidth + 20);
                double barHeight = item.Value * heightScale;
                double top = canvasHeight - barHeight - 20;

                // Draw bar
                var bar = new Rectangle
                {
                    Width = barWidth,
                    Height = barHeight,
                    Fill = new SolidColorBrush(color),
                    RadiusX = 4,
                    RadiusY = 4
                };

                Canvas.SetLeft(bar, left);
                Canvas.SetTop(bar, top);
                ChartCanvas.Children.Add(bar);

                // Draw value label on top of bar
                var valueText = new TextBlock
                {
                    Text = item.Value.ToString(),
                    FontSize = 12,
                    FontWeight = Microsoft.UI.Text.FontWeights.SemiBold,
                    TextAlignment = TextAlignment.Center,
                    Width = barWidth
                };

                Canvas.SetLeft(valueText, left);
                Canvas.SetTop(valueText, top - 20);
                ChartCanvas.Children.Add(valueText);

                // Add to legend
                var legendItem = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Spacing = 8
                };

                var colorBox = new Border
                {
                    Width = 16,
                    Height = 16,
                    Background = new SolidColorBrush(color),
                    CornerRadius = new CornerRadius(2)
                };

                var labelText = new TextBlock
                {
                    Text = item.Label,
                    FontSize = 12,
                    VerticalAlignment = VerticalAlignment.Center
                };

                legendItem.Children.Add(colorBox);
                legendItem.Children.Add(labelText);
                LegendItems.Items.Add(legendItem);
            }
        }
    }

    public class ChartDataItem
    {
        public string Label { get; set; } = string.Empty;
        public double Value { get; set; }
        public string? Color { get; set; }
    }
}
