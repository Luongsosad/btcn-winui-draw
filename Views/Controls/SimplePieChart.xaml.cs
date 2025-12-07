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
    public sealed partial class SimplePieChart : UserControl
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

        public SimplePieChart()
        {
            InitializeComponent();
        }

        public void SetData(List<ChartDataItem> data)
        {
            _data = data ?? new List<ChartDataItem>();
            DrawChart();
        }

        private void DrawChart()
        {
            ChartCanvas.Children.Clear();
            LegendPanel.Children.Clear();

            if (_data == null || !_data.Any())
            {
                return;
            }

            double total = _data.Sum(d => d.Value);
            if (total <= 0)
            {
                return;
            }

            double centerX = 100;
            double centerY = 100;
            double radius = 90;
            double startAngle = -90; // Start from top

            for (int i = 0; i < _data.Count; i++)
            {
                var item = _data[i];
                var color = _colors[i % _colors.Count];

                double percentage = item.Value / total;
                double sweepAngle = percentage * 360;

                if (sweepAngle > 0)
                {
                    // Draw pie slice
                    var slice = CreatePieSlice(centerX, centerY, radius, startAngle, sweepAngle, color);
                    ChartCanvas.Children.Add(slice);

                    // Draw percentage label
                    if (percentage > 0.05) // Only show label if > 5%
                    {
                        double labelAngle = startAngle + sweepAngle / 2;
                        double labelRadius = radius * 0.7;
                        double labelX = centerX + labelRadius * Math.Cos(labelAngle * Math.PI / 180);
                        double labelY = centerY + labelRadius * Math.Sin(labelAngle * Math.PI / 180);

                        var label = new TextBlock
                        {
                            Text = $"{percentage:P0}",
                            FontSize = 12,
                            FontWeight = Microsoft.UI.Text.FontWeights.Bold,
                            Foreground = new SolidColorBrush(Color.FromArgb(255, 255, 255, 255)),
                            TextAlignment = TextAlignment.Center
                        };

                        Canvas.SetLeft(label, labelX - 20);
                        Canvas.SetTop(label, labelY - 10);
                        ChartCanvas.Children.Add(label);
                    }

                    startAngle += sweepAngle;
                }

                // Add to legend
                var legendItem = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Spacing = 8
                };

                var colorBox = new Border
                {
                    Width = 20,
                    Height = 20,
                    Background = new SolidColorBrush(color),
                    CornerRadius = new CornerRadius(3)
                };

                var legendText = new StackPanel();
                
                var labelText = new TextBlock
                {
                    Text = item.Label,
                    FontSize = 13,
                    FontWeight = Microsoft.UI.Text.FontWeights.SemiBold
                };

                var valueText = new TextBlock
                {
                    Text = $"{item.Value} ({percentage:P1})",
                    FontSize = 11,
                    Foreground = (Brush)Application.Current.Resources["TextFillColorSecondaryBrush"]
                };

                legendText.Children.Add(labelText);
                legendText.Children.Add(valueText);
                legendItem.Children.Add(colorBox);
                legendItem.Children.Add(legendText);
                LegendPanel.Children.Add(legendItem);
            }
        }

        private Path CreatePieSlice(double centerX, double centerY, double radius, double startAngle, double sweepAngle, Color color)
        {
            double startAngleRad = startAngle * Math.PI / 180;
            double endAngleRad = (startAngle + sweepAngle) * Math.PI / 180;

            double x1 = centerX + radius * Math.Cos(startAngleRad);
            double y1 = centerY + radius * Math.Sin(startAngleRad);
            double x2 = centerX + radius * Math.Cos(endAngleRad);
            double y2 = centerY + radius * Math.Sin(endAngleRad);

            bool isLargeArc = sweepAngle > 180;

            var pathFigure = new PathFigure
            {
                StartPoint = new Windows.Foundation.Point(centerX, centerY),
                IsClosed = true
            };

            pathFigure.Segments.Add(new LineSegment
            {
                Point = new Windows.Foundation.Point(x1, y1)
            });

            pathFigure.Segments.Add(new ArcSegment
            {
                Point = new Windows.Foundation.Point(x2, y2),
                Size = new Windows.Foundation.Size(radius, radius),
                IsLargeArc = isLargeArc,
                SweepDirection = SweepDirection.Clockwise
            });

            var pathGeometry = new PathGeometry();
            pathGeometry.Figures.Add(pathFigure);

            var path = new Path
            {
                Fill = new SolidColorBrush(color),
                Data = pathGeometry,
                Stroke = new SolidColorBrush(Color.FromArgb(255, 255, 255, 255)),
                StrokeThickness = 2
            };

            return path;
        }
    }
}
