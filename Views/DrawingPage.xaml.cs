using BTCN.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Microsoft.UI.Xaml.Navigation;
using Windows.Foundation;
using System;
using System.Linq;
using BTCN.Models.Drawing;

namespace BTCN.Views
{
    public sealed partial class DrawingPage : Page
    {
        public DrawingViewModel ViewModel { get; }
        private bool _isDrawing = false;

        public DrawingPage()
        {
            InitializeComponent();
            ViewModel = App.GetService<DrawingViewModel>();
            DataContext = ViewModel;

            // DON'T subscribe to CollectionChanged - we'll render manually
            // ViewModel.Shapes.CollectionChanged += Shapes_CollectionChanged;
            
            // Add page-level keyboard handler
            this.KeyDown += DrawingPage_KeyDown;
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            ViewModel.OnNavigatedTo(e.Parameter);
        }

        private async void DrawingPage_KeyDown(object sender, KeyRoutedEventArgs e)
        {
            // Enter or Escape to finish polygon
            if (e.Key == Windows.System.VirtualKey.Enter || e.Key == Windows.System.VirtualKey.Escape)
            {
                if (ViewModel.CurrentTool == Helpers.Constants.DrawingTools.Polygon)
                {
                    await ViewModel.FinishPolygonAsync();
                    RenderShapes();
                    e.Handled = true;
                }
            }
        }

        private void RenderingPage_CompositionTargetRendering(SwapChainPanel sender, object args)
        {
            // Manual render on each frame
            RenderShapes();
        }

        private void DrawingCanvas_PointerPressed(object sender, PointerRoutedEventArgs e)
        {
            try
            {
                var point = e.GetCurrentPoint(DrawingCanvas).Position;
                var properties = e.GetCurrentPoint(DrawingCanvas).Properties;

                // Right click to finish polygon
                if (properties.IsRightButtonPressed && 
                    ViewModel.CurrentTool == Helpers.Constants.DrawingTools.Polygon)
                {
                    _ = ViewModel.FinishPolygonAsync();
                    RenderShapes();
                    e.Handled = true;
                    return;
                }

                // Left click for drawing
                if (properties.IsLeftButtonPressed)
                {
                    // For Triangle and Polygon - just add point
                    if (ViewModel.CurrentTool == Helpers.Constants.DrawingTools.Triangle ||
                        ViewModel.CurrentTool == Helpers.Constants.DrawingTools.Polygon)
                    {
                        ViewModel.StartDrawing(point);
                        RenderShapes(); // Manual render
                        e.Handled = true;
                        return;
                    }

                    // For drag-based tools
                    _isDrawing = true;
                    ViewModel.StartDrawing(point);
                    DrawingCanvas.CapturePointer(e.Pointer);
                    RenderShapes(); // Initial render
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"PointerPressed error: {ex.Message}");
            }
        }

        private void DrawingCanvas_PointerMoved(object sender, PointerRoutedEventArgs e)
        {
            try
            {
                var point = e.GetCurrentPoint(DrawingCanvas).Position;

                // Update preview for Triangle and Polygon
                if ((ViewModel.CurrentTool == Helpers.Constants.DrawingTools.Triangle ||
                    ViewModel.CurrentTool == Helpers.Constants.DrawingTools.Polygon) &&
                    ViewModel.Shapes.Count > 0)
                {
                    ViewModel.UpdateDrawing(point);
                    RenderShapes(); // Manual render
                    return;
                }

                // Update drag-based shapes only when dragging
                if (!_isDrawing) return;

                ViewModel.UpdateDrawing(point);
                RenderShapes(); // Manual render
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"PointerMoved error: {ex.Message}");
            }
        }

        private async void DrawingCanvas_PointerReleased(object sender, PointerRoutedEventArgs e)
        {
            try
            {
                // For Triangle and Polygon - no release handling needed
                if (ViewModel.CurrentTool == Helpers.Constants.DrawingTools.Triangle ||
                    ViewModel.CurrentTool == Helpers.Constants.DrawingTools.Polygon)
                {
                    // Triangle auto-saves after 3rd click
                    if (ViewModel.CurrentTool == Helpers.Constants.DrawingTools.Triangle)
                    {
                        await ViewModel.EndDrawingAsync();
                        RenderShapes(); // Manual render after save
                    }
                    return;
                }

                // For drag-based tools
                if (!_isDrawing) return;

                _isDrawing = false;
                DrawingCanvas.ReleasePointerCapture(e.Pointer);
                
                await ViewModel.EndDrawingAsync();
                RenderShapes(); // Manual render after save
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"PointerReleased error: {ex.Message}");
            }
        }

        private void RenderShapes()
        {
            try
            {
                DrawingCanvas.Children.Clear();

                foreach (var shape in ViewModel.Shapes)
                {
                    UIElement? element = shape switch
                    {
                        LineShape line => CreateLine(line),
                        RectangleShape rect => CreateRectangle(rect),
                        CircleShape circle => CreateEllipse(circle.Center, circle.Radius, circle.Radius, circle),
                        OvalShape oval => CreateEllipse(oval.Center, oval.RadiusX, oval.RadiusY, oval),
                        TriangleShape triangle => CreatePolygon(new[] { triangle.Point1, triangle.Point2, triangle.Point3 }, triangle),
                        PolygonShape polygon => CreatePolygon(polygon.Points.ToArray(), polygon),
                        _ => null
                    };

                    if (element != null)
                    {
                        DrawingCanvas.Children.Add(element);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"RenderShapes error: {ex.Message}");
            }
        }

        private Line CreateLine(LineShape shape)
        {
            return new Line
            {
                X1 = shape.StartPoint.X,
                Y1 = shape.StartPoint.Y,
                X2 = shape.EndPoint.X,
                Y2 = shape.EndPoint.Y,
                Stroke = GetBrush(shape.StrokeColor),
                StrokeThickness = shape.StrokeThickness,
                StrokeDashArray = GetStrokeDashArray(shape.StrokeStyle)
            };
        }

        private Rectangle CreateRectangle(RectangleShape shape)
        {
            var rect = new Rectangle
            {
                Width = shape.Width,
                Height = shape.Height,
                Stroke = GetBrush(shape.StrokeColor),
                StrokeThickness = shape.StrokeThickness,
                StrokeDashArray = GetStrokeDashArray(shape.StrokeStyle)
            };

            if (!string.IsNullOrEmpty(shape.FillColor))
            {
                rect.Fill = GetBrush(shape.FillColor);
            }

            Canvas.SetLeft(rect, shape.TopLeft.X);
            Canvas.SetTop(rect, shape.TopLeft.Y);

            return rect;
        }

        private Ellipse CreateEllipse(Point center, double radiusX, double radiusY, DrawableShape shape)
        {
            var ellipse = new Ellipse
            {
                Width = radiusX * 2,
                Height = radiusY * 2,
                Stroke = GetBrush(shape.StrokeColor),
                StrokeThickness = shape.StrokeThickness,
                StrokeDashArray = GetStrokeDashArray(shape.StrokeStyle)
            };

            if (!string.IsNullOrEmpty(shape.FillColor))
            {
                ellipse.Fill = GetBrush(shape.FillColor);
            }

            Canvas.SetLeft(ellipse, center.X - radiusX);
            Canvas.SetTop(ellipse, center.Y - radiusY);

            return ellipse;
        }

        private Polygon CreatePolygon(Point[] points, DrawableShape shape)
        {
            var polygon = new Polygon
            {
                Stroke = GetBrush(shape.StrokeColor),
                StrokeThickness = shape.StrokeThickness,
                StrokeDashArray = GetStrokeDashArray(shape.StrokeStyle)
            };

            if (!string.IsNullOrEmpty(shape.FillColor))
            {
                polygon.Fill = GetBrush(shape.FillColor);
            }

            foreach (var point in points)
            {
                polygon.Points.Add(point);
            }

            return polygon;
        }

        private SolidColorBrush GetBrush(string colorHex)
        {
            try
            {
                // Remove # if present
                colorHex = colorHex.TrimStart('#');
                
                byte a = 255;
                byte r, g, b;

                if (colorHex.Length == 6)
                {
                    r = Convert.ToByte(colorHex.Substring(0, 2), 16);
                    g = Convert.ToByte(colorHex.Substring(2, 2), 16);
                    b = Convert.ToByte(colorHex.Substring(4, 2), 16);
                }
                else if (colorHex.Length == 8)
                {
                    a = Convert.ToByte(colorHex.Substring(0, 2), 16);
                    r = Convert.ToByte(colorHex.Substring(2, 2), 16);
                    g = Convert.ToByte(colorHex.Substring(4, 2), 16);
                    b = Convert.ToByte(colorHex.Substring(6, 2), 16);
                }
                else
                {
                    return new SolidColorBrush(Windows.UI.Color.FromArgb(255, 0, 0, 0));
                }

                return new SolidColorBrush(Windows.UI.Color.FromArgb(a, r, g, b));
            }
            catch
            {
                return new SolidColorBrush(Windows.UI.Color.FromArgb(255, 0, 0, 0));
            }
        }

        private DoubleCollection? GetStrokeDashArray(string style)
        {
            return style switch
            {
                "Dashed" => new DoubleCollection { 4, 2 },
                "Dotted" => new DoubleCollection { 1, 2 },
                _ => null
            };
        }

        private void StrokeThicknessComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Handler for stroke thickness combo box
            // Binding already handles the value update
        }

        private void StrokeColorPicker_ColorChanged(ColorPicker sender, ColorChangedEventArgs args)
        {
            var color = args.NewColor;
            ViewModel.StrokeColor = $"#{color.R:X2}{color.G:X2}{color.B:X2}";
        }

        private void FillColorPicker_ColorChanged(ColorPicker sender, ColorChangedEventArgs args)
        {
            var color = args.NewColor;
            ViewModel.FillColor = $"#{color.R:X2}{color.G:X2}{color.B:X2}";
        }
    }
}
