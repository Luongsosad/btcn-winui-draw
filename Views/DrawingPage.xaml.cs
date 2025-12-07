using BTCN.ViewModels;
using BTCN.Models;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.UI.Xaml.Markup;
using Windows.Foundation;
using System;
using System.Linq;
using System.Collections.Generic;
using BTCN.Models.Drawing;
using System.ComponentModel;
using CanvasModel = BTCN.Models.Canvas;
using CanvasControl = Microsoft.UI.Xaml.Controls.Canvas;

namespace BTCN.Views
{
    public sealed partial class DrawingPage : Page, INotifyPropertyChanged
    {
        public DrawingViewModel ViewModel { get; }
        private bool _isDrawing = false;
        private bool _isDraggingShape = false;
        private bool _isResizingShape = false;
        private Point _dragStartPoint;
        private string _resizeHandle = ""; // "TopLeft", "TopRight", "BottomLeft", "BottomRight", "Top", "Bottom", "Left", "Right"
        private DrawableShape? _resizeShapeSnapshot; // Store original shape data for resize
        private bool _isUpdatingColorPicker = false; // Flag to prevent event loop
        private bool _isNavigatingAway = false; // Flag to prevent navigation loop

        public event PropertyChangedEventHandler? PropertyChanged;

        public DrawingPage()
        {
            InitializeComponent();
            ViewModel = App.GetService<DrawingViewModel>();
            DataContext = ViewModel;

            // Subscribe to Shapes collection changed for loading from DB
            ViewModel.Shapes.CollectionChanged += (s, e) => 
            {
                System.Diagnostics.Debug.WriteLine($">>> Shapes collection changed, rendering...");
                RenderShapes();
            };
            
            // Subscribe to SelectedShape changes to update properties panel
            ViewModel.PropertyChanged += ViewModel_PropertyChanged;
            
            // Subscribe to BackToCanvasPicker requests
            ViewModel.RequestBackToCanvasPicker += async (s, e) => await HandleBackToCanvasPicker();
            
            // Add page-level keyboard handler
            this.KeyDown += DrawingPage_KeyDown;
        }

        private async System.Threading.Tasks.Task HandleBackToCanvasPicker()
        {
            if (ViewModel.HasUnsavedWork())
            {
                var dialog = new ContentDialog
                {
                    Title = "Unsaved Changes",
                    Content = "You have unsaved changes. Do you want to save before going back?",
                    PrimaryButtonText = "Save",
                    SecondaryButtonText = "Don't Save",
                    CloseButtonText = "Cancel",
                    DefaultButton = ContentDialogButton.Primary,
                    XamlRoot = this.XamlRoot
                };

                var result = await dialog.ShowAsync();

                if (result == ContentDialogResult.Primary)
                {
                    // Save and go back
                    await ViewModel.SaveCanvasCommand.ExecuteAsync(null);
                    ViewModel.ConfirmBackToCanvasPicker();
                }
                else if (result == ContentDialogResult.Secondary)
                {
                    // Don't save, restore and go back
                    ViewModel.RestoreOriginalState();
                    ViewModel.ConfirmBackToCanvasPicker();
                }
                // If Cancel, do nothing
            }
            else
            {
                // No unsaved changes, go back directly
                ViewModel.ConfirmBackToCanvasPicker();
            }
        }

        private void ViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ViewModel.SelectedShape))
            {
                // Use DispatcherQueue to ensure UI is updated first
                DispatcherQueue.TryEnqueue(() =>
                {
                    UpdateSelectedShapeProperties();
                });
            }
            else if (e.PropertyName == nameof(ViewModel.StrokeColor))
            {
                // Update toolbar stroke color picker
                if (StrokeColorPicker != null)
                {
                    try
                    {
                        var strokeColor = ColorFromHex(ViewModel.StrokeColor);
                        StrokeColorPicker.Color = strokeColor;
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($">>> Error updating toolbar stroke color: {ex.Message}");
                    }
                }
            }
            else if (e.PropertyName == nameof(ViewModel.FillColor))
            {
                // Update toolbar fill color picker
                if (FillColorPicker != null)
                {
                    try
                    {
                        var fillColor = ColorFromHex(ViewModel.FillColor);
                        FillColorPicker.Color = fillColor;
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($">>> Error updating toolbar fill color: {ex.Message}");
                    }
                }
            }
        }

        private void UpdateSelectedShapeProperties()
        {
            if (ViewModel.SelectedShape != null)
            {
                _isUpdatingColorPicker = true; // Set flag to prevent event triggering
                
                SelectedShapeHasFill = !string.IsNullOrEmpty(ViewModel.SelectedShape.FillColor);
                
                // Update color pickers if they exist
                if (SelectedShapeStrokeColorPicker != null)
                {
                    try
                    {
                        var strokeColor = ColorFromHex(ViewModel.SelectedShape.StrokeColor);
                        SelectedShapeStrokeColorPicker.Color = strokeColor;
                        System.Diagnostics.Debug.WriteLine($">>> Updated stroke color picker to: {ViewModel.SelectedShape.StrokeColor}");
                    }
                    catch (Exception ex) 
                    {
                        System.Diagnostics.Debug.WriteLine($">>> Error updating stroke color: {ex.Message}");
                    }
                }

                if (SelectedShapeFillColorPicker != null && SelectedShapeHasFill)
                {
                    try
                    {
                        var fillColor = ColorFromHex(ViewModel.SelectedShape.FillColor ?? "#FFFFFF");
                        SelectedShapeFillColorPicker.Color = fillColor;
                        System.Diagnostics.Debug.WriteLine($">>> Updated fill color picker to: {ViewModel.SelectedShape.FillColor}");
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($">>> Error updating fill color: {ex.Message}");
                    }
                }
                
                _isUpdatingColorPicker = false; // Clear flag after update
            }
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            ViewModel.OnNavigatedTo(e.Parameter);
        }

        protected override async void OnNavigatingFrom(NavigatingCancelEventArgs e)
        {
            // If already navigating, allow it to proceed
            if (_isNavigatingAway)
            {
                base.OnNavigatingFrom(e);
                return;
            }

            // Check for unsaved changes
            if (ViewModel.HasUnsavedWork())
            {
                // Cancel navigation temporarily
                e.Cancel = true;

                // Show warning dialog
                var dialog = new ContentDialog
                {
                    Title = "Unsaved Changes",
                    Content = "You have unsaved changes. Do you want to save before leaving?",
                    PrimaryButtonText = "Save",
                    SecondaryButtonText = "Don't Save",
                    CloseButtonText = "Cancel",
                    DefaultButton = ContentDialogButton.Primary,
                    XamlRoot = this.XamlRoot
                };

                var result = await dialog.ShowAsync();

                if (result == ContentDialogResult.Primary)
                {
                    // Save and navigate
                    await ViewModel.SaveCanvasCommand.ExecuteAsync(null);
                    _isNavigatingAway = true;
                    Frame.Navigate(e.SourcePageType, e.Parameter);
                }
                else if (result == ContentDialogResult.Secondary)
                {
                    // Don't save, restore original state and navigate
                    ViewModel.RestoreOriginalState();
                    _isNavigatingAway = true;
                    Frame.Navigate(e.SourcePageType, e.Parameter);
                }
                else
                {
                    // Cancel - notify that navigation was cancelled
                    System.Diagnostics.Debug.WriteLine(">>> User cancelled navigation from DrawingPage");
                    // Navigation is already cancelled by e.Cancel = true
                }
            }
            else
            {
                base.OnNavigatingFrom(e);
            }
        }

        private void CanvasBackgroundColorPicker_ColorChanged(ColorPicker sender, ColorChangedEventArgs args)
        {
            if (ViewModel.CurrentCanvas == null) return;
            
            var color = args.NewColor;
            var colorHex = $"#{color.R:X2}{color.G:X2}{color.B:X2}";
            
            ViewModel.CurrentCanvas.BackgroundColor = colorHex;
            System.Diagnostics.Debug.WriteLine($">>> Canvas background changed to: {colorHex}");
        }

        private async void DrawingPage_KeyDown(object sender, KeyRoutedEventArgs e)
        {
            // Delete key to remove selected shape
            if (e.Key == Windows.System.VirtualKey.Delete && ViewModel.SelectedShape != null)
            {
                await ViewModel.DeleteShapeCommand.ExecuteAsync(null);
                RenderShapes();
                e.Handled = true;
                return;
            }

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

        // ===== CANVAS PICKER EVENTS =====
        
        private async void CanvasPicker_CanvasSelected(object sender, CanvasModel canvas)
        {
            await ViewModel.LoadCanvasAsync(canvas);
        }

        private void CanvasPicker_NewCanvasRequested(object sender, CanvasModel canvas)
        {
            ViewModel.CurrentCanvas = canvas;
            ViewModel.ShowCanvasPicker = false;
        }

        // ===== PROPERTIES PANEL =====

        private bool _selectedShapeHasFill;
        public bool SelectedShapeHasFill
        {
            get => _selectedShapeHasFill;
            set
            {
                if (_selectedShapeHasFill != value)
                {
                    _selectedShapeHasFill = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedShapeHasFill)));
                }
            }
        }

        private void SelectedShapeStrokeColorPicker_Loaded(object sender, RoutedEventArgs e)
        {
            // Update color when picker is loaded
            if (ViewModel.SelectedShape != null && sender is ColorPicker picker)
            {
                _isUpdatingColorPicker = true;
                try
                {
                    var strokeColor = ColorFromHex(ViewModel.SelectedShape.StrokeColor);
                    picker.Color = strokeColor;
                    System.Diagnostics.Debug.WriteLine($">>> Loaded stroke color picker with: {ViewModel.SelectedShape.StrokeColor}");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($">>> Error loading stroke color: {ex.Message}");
                }
                finally
                {
                    _isUpdatingColorPicker = false;
                }
            }
        }

        private void SelectedShapeFillColorPicker_Loaded(object sender, RoutedEventArgs e)
        {
            // Update color when picker is loaded
            if (ViewModel.SelectedShape != null && sender is ColorPicker picker && !string.IsNullOrEmpty(ViewModel.SelectedShape.FillColor))
            {
                _isUpdatingColorPicker = true;
                try
                {
                    var fillColor = ColorFromHex(ViewModel.SelectedShape.FillColor);
                    picker.Color = fillColor;
                    System.Diagnostics.Debug.WriteLine($">>> Loaded fill color picker with: {ViewModel.SelectedShape.FillColor}");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($">>> Error loading fill color: {ex.Message}");
                }
                finally
                {
                    _isUpdatingColorPicker = false;
                }
            }
        }

        private async void SelectedShape_StrokeColorChanged(ColorPicker sender, ColorChangedEventArgs args)
        {
            // Skip if we're updating the picker programmatically
            if (_isUpdatingColorPicker) return;
            
            if (ViewModel.SelectedShape == null) return;
            
            var color = args.NewColor;
            var colorHex = $"#{color.R:X2}{color.G:X2}{color.B:X2}";
            
            System.Diagnostics.Debug.WriteLine($">>> User changed stroke color to: {colorHex}");
            
            ViewModel.SelectedShape.StrokeColor = colorHex;
            
            // Sync with main toolbar stroke color
            ViewModel.StrokeColor = colorHex;
            
            RenderShapes();
            ViewModel.MarkShapeModified();
        }

        private async void SelectedShape_FillColorChanged(ColorPicker sender, ColorChangedEventArgs args)
        {
            // Skip if we're updating the picker programmatically
            if (_isUpdatingColorPicker) return;
            
            if (ViewModel.SelectedShape == null) return;
            
            var color = args.NewColor;
            var colorHex = $"#{color.R:X2}{color.G:X2}{color.B:X2}";
            
            System.Diagnostics.Debug.WriteLine($">>> User changed fill color to: {colorHex}");
            
            ViewModel.SelectedShape.FillColor = colorHex;
            
            // Sync with main toolbar fill color
            ViewModel.FillColor = colorHex;
            
            RenderShapes();
            ViewModel.MarkShapeModified();
        }

        private async void SelectedShape_PropertyChanged(object sender, Microsoft.UI.Xaml.Controls.Primitives.RangeBaseValueChangedEventArgs e)
        {
            if (ViewModel.SelectedShape == null) return;
            
            // Sync stroke thickness with main toolbar
            ViewModel.StrokeThickness = ViewModel.SelectedShape.StrokeThickness;
            
            RenderShapes();
            ViewModel.MarkShapeModified();
        }

        private async void SelectedShape_FillChanged(object sender, RoutedEventArgs e)
        {
            if (ViewModel.SelectedShape == null) return;
            
            // Skip if we're updating programmatically
            if (_isUpdatingColorPicker)
            {
                System.Diagnostics.Debug.WriteLine($">>> Ignoring programmatic fill checkbox change");
                return;
            }
            
            if (SelectedShapeHasFill)
            {
                // Only set to white if FillColor is currently null/empty
                if (string.IsNullOrEmpty(ViewModel.SelectedShape.FillColor))
                {
                    ViewModel.SelectedShape.FillColor = "#FFFFFF";
                    if (SelectedShapeFillColorPicker != null)
                    {
                        SelectedShapeFillColorPicker.Color = Windows.UI.Color.FromArgb(255, 255, 255, 255);
                    }
                }
                // Otherwise keep the existing color
            }
            else
            {
                ViewModel.SelectedShape.FillColor = null;
            }
            
            RenderShapes();
            ViewModel.MarkShapeModified();
        }

        // ===== DRAWING CANVAS EVENTS =====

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

                // Left click for drawing or selecting
                if (properties.IsLeftButtonPressed)
                {
                    // SELECT TOOL: Try to select a shape or resize handle
                    if (ViewModel.CurrentTool == Helpers.Constants.DrawingTools.Select)
                    {
                        // First, check if clicked on a resize handle
                        var handle = HitTestResizeHandle(point);
                        if (handle != null && ViewModel.SelectedShape != null)
                        {
                            _isResizingShape = true;
                            _resizeHandle = handle;
                            _dragStartPoint = point;
                            _resizeShapeSnapshot = CloneShape(ViewModel.SelectedShape);
                            DrawingCanvas.CapturePointer(e.Pointer);
                            e.Handled = true;
                            return;
                        }

                        // Otherwise, try to select a shape
                        var selectedShape = HitTestShape(point);
                        if (selectedShape != null)
                        {
                            ViewModel.SelectedShape = selectedShape;
                            _isDraggingShape = true;
                            _dragStartPoint = point;
                            DrawingCanvas.CapturePointer(e.Pointer);
                            RenderShapes();
                        }
                        else
                        {
                            ViewModel.SelectedShape = null;
                            RenderShapes();
                        }
                        e.Handled = true;
                        return;
                    }

                    // For Triangle and Polygon - just add point
                    if (ViewModel.CurrentTool == Helpers.Constants.DrawingTools.Triangle ||
                        ViewModel.CurrentTool == Helpers.Constants.DrawingTools.Polygon)
                    {
                        ViewModel.StartDrawing(point);
                        RenderShapes();
                        e.Handled = true;
                        return;
                    }

                    // For drag-based tools
                    _isDrawing = true;
                    ViewModel.StartDrawing(point);
                    DrawingCanvas.CapturePointer(e.Pointer);
                    RenderShapes();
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

                // RESIZE SELECTED SHAPE
                if (_isResizingShape && ViewModel.SelectedShape != null && _resizeShapeSnapshot != null)
                {
                    ResizeShape(ViewModel.SelectedShape, _resizeShapeSnapshot, _dragStartPoint, point, _resizeHandle);
                    RenderShapes();
                    return;
                }

                // DRAG SELECTED SHAPE
                if (_isDraggingShape && ViewModel.SelectedShape != null)
                {
                    var delta = new Point(point.X - _dragStartPoint.X, point.Y - _dragStartPoint.Y);
                    MoveShape(ViewModel.SelectedShape, delta);
                    _dragStartPoint = point;
                    RenderShapes();
                    return;
                }

                // Update preview for Triangle and Polygon
                if ((ViewModel.CurrentTool == Helpers.Constants.DrawingTools.Triangle ||
                    ViewModel.CurrentTool == Helpers.Constants.DrawingTools.Polygon) &&
                    ViewModel.Shapes.Count > 0)
                {
                    ViewModel.UpdateDrawing(point);
                    RenderShapes();
                    return;
                }

                // Update drag-based shapes only when dragging
                if (!_isDrawing) return;

                ViewModel.UpdateDrawing(point);
                RenderShapes();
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
                // FINISH RESIZING SELECTED SHAPE
                if (_isResizingShape)
                {
                    _isResizingShape = false;
                    _resizeHandle = "";
                    _resizeShapeSnapshot = null;
                    DrawingCanvas.ReleasePointerCapture(e.Pointer);
                    
                    if (ViewModel.SelectedShape != null)
                    {
                        ViewModel.MarkShapeModified();
                    }
                    return;
                }

                // FINISH DRAGGING SELECTED SHAPE
                if (_isDraggingShape)
                {
                    _isDraggingShape = false;
                    DrawingCanvas.ReleasePointerCapture(e.Pointer);
                    
                    if (ViewModel.SelectedShape != null)
                    {
                        ViewModel.MarkShapeModified();
                    }
                    return;
                }

                // For Triangle and Polygon - no release handling needed
                if (ViewModel.CurrentTool == Helpers.Constants.DrawingTools.Triangle ||
                    ViewModel.CurrentTool == Helpers.Constants.DrawingTools.Polygon)
                {
                    if (ViewModel.CurrentTool == Helpers.Constants.DrawingTools.Triangle)
                    {
                        await ViewModel.EndDrawingAsync();
                        RenderShapes();
                    }
                    return;
                }

                // For drag-based tools
                if (!_isDrawing) return;

                _isDrawing = false;
                DrawingCanvas.ReleasePointerCapture(e.Pointer);
                
                await ViewModel.EndDrawingAsync();
                RenderShapes();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"PointerReleased error: {ex.Message}");
            }
        }

        // ===== RENDERING =====

        private void RenderShapes()
        {
            try
            {
                DrawingCanvas.Children.Clear();

                foreach (var shape in ViewModel.Shapes)
                {
                    bool isSelected = shape == ViewModel.SelectedShape;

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
                        
                        // Draw selection highlight behind the shape (without modifying the shape itself)
                        if (isSelected)
                        {
                            DrawSelectionHighlight(shape);
                        }
                    }
                }
                
                // Draw resize handles for selected shape
                if (ViewModel.SelectedShape != null)
                {
                    DrawResizeHandles(ViewModel.SelectedShape);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"RenderShapes error: {ex.Message}");
            }
        }

        private void DrawSelectionHighlight(DrawableShape shape)
        {
            const double highlightPadding = 4;
            var highlightColor = new SolidColorBrush(Windows.UI.Color.FromArgb(128, 0, 120, 212)); // Semi-transparent blue
            var highlightBorder = new SolidColorBrush(Windows.UI.Color.FromArgb(255, 0, 120, 212)); // Solid blue border

            switch (shape)
            {
                case LineShape line:
                    // For lines, draw a thicker line behind
                    var highlightLine = new Line
                    {
                        X1 = line.StartPoint.X,
                        Y1 = line.StartPoint.Y,
                        X2 = line.EndPoint.X,
                        Y2 = line.EndPoint.Y,
                        Stroke = highlightColor,
                        StrokeThickness = line.StrokeThickness + 6,
                        Opacity = 0.5
                    };
                    DrawingCanvas.Children.Insert(DrawingCanvas.Children.Count - 1, highlightLine);
                    break;

                case RectangleShape rect:
                    // Draw highlight rectangle behind
                    var highlightRect = new Rectangle
                    {
                        Width = rect.Width + highlightPadding * 2,
                        Height = rect.Height + highlightPadding * 2,
                        Stroke = highlightBorder,
                        StrokeThickness = 2,
                        Fill = new SolidColorBrush(Windows.UI.Color.FromArgb(30, 0, 120, 212)),
                        StrokeDashArray = new DoubleCollection { 4, 2 }
                    };
                    CanvasControl.SetLeft(highlightRect, rect.TopLeft.X - highlightPadding);
                    CanvasControl.SetTop(highlightRect, rect.TopLeft.Y - highlightPadding);
                    DrawingCanvas.Children.Insert(DrawingCanvas.Children.Count - 1, highlightRect);
                    break;

                case CircleShape circle:
                    // Draw highlight ellipse behind
                    var highlightCircle = new Ellipse
                    {
                        Width = (circle.Radius + highlightPadding) * 2,
                        Height = (circle.Radius + highlightPadding) * 2,
                        Stroke = highlightBorder,
                        StrokeThickness = 2,
                        Fill = new SolidColorBrush(Windows.UI.Color.FromArgb(30, 0, 120, 212)),
                        StrokeDashArray = new DoubleCollection { 4, 2 }
                    };
                    CanvasControl.SetLeft(highlightCircle, circle.Center.X - circle.Radius - highlightPadding);
                    CanvasControl.SetTop(highlightCircle, circle.Center.Y - circle.Radius - highlightPadding);
                    DrawingCanvas.Children.Insert(DrawingCanvas.Children.Count - 1, highlightCircle);
                    break;

                case OvalShape oval:
                    // Draw highlight ellipse behind
                    var highlightOval = new Ellipse
                    {
                        Width = (oval.RadiusX + highlightPadding) * 2,
                        Height = (oval.RadiusY + highlightPadding) * 2,
                        Stroke = highlightBorder,
                        StrokeThickness = 2,
                        Fill = new SolidColorBrush(Windows.UI.Color.FromArgb(30, 0, 120, 212)),
                        StrokeDashArray = new DoubleCollection { 4, 2 }
                    };
                    CanvasControl.SetLeft(highlightOval, oval.Center.X - oval.RadiusX - highlightPadding);
                    CanvasControl.SetTop(highlightOval, oval.Center.Y - oval.RadiusY - highlightPadding);
                    DrawingCanvas.Children.Insert(DrawingCanvas.Children.Count - 1, highlightOval);
                    break;

                case TriangleShape triangle:
                case PolygonShape polygon:
                    // For polygons, draw bounding box
                    var bounds = GetShapeBounds(shape);
                    if (bounds != null)
                    {
                        var (left, top, right, bottom) = bounds.Value;
                        var highlightBox = new Rectangle
                        {
                            Width = (right - left) + highlightPadding * 2,
                            Height = (bottom - top) + highlightPadding * 2,
                            Stroke = highlightBorder,
                            StrokeThickness = 2,
                            Fill = new SolidColorBrush(Windows.UI.Color.FromArgb(30, 0, 120, 212)),
                            StrokeDashArray = new DoubleCollection { 4, 2 }
                        };
                        CanvasControl.SetLeft(highlightBox, left - highlightPadding);
                        CanvasControl.SetTop(highlightBox, top - highlightPadding);
                        DrawingCanvas.Children.Insert(DrawingCanvas.Children.Count - 1, highlightBox);
                    }
                    break;
            }
        }

        private void DrawResizeHandles(DrawableShape shape)
        {
            const double handleSize = 8;
            var handleColor = new SolidColorBrush(Windows.UI.Color.FromArgb(255, 0, 120, 212));
            var handleBorder = new SolidColorBrush(Windows.UI.Color.FromArgb(255, 255, 255, 255));

            // Get bounds of the shape
            var bounds = GetShapeBounds(shape);
            if (bounds == null) return;

            var (left, top, right, bottom) = bounds.Value;

            // Create 8 resize handles (corners + edges)
            var handles = new[]
            {
                ("TopLeft", left, top),
                ("Top", (left + right) / 2, top),
                ("TopRight", right, top),
                ("Right", right, (top + bottom) / 2),
                ("BottomRight", right, bottom),
                ("Bottom", (left + right) / 2, bottom),
                ("BottomLeft", left, bottom),
                ("Left", left, (top + bottom) / 2)
            };

            foreach (var (name, x, y) in handles)
            {
                var handle = new Rectangle
                {
                    Width = handleSize,
                    Height = handleSize,
                    Fill = handleColor,
                    Stroke = handleBorder,
                    StrokeThickness = 1,
                    Tag = name // Store handle name for hit testing
                };

                CanvasControl.SetLeft(handle, x - handleSize / 2);
                CanvasControl.SetTop(handle, y - handleSize / 2);

                DrawingCanvas.Children.Add(handle);
            }
        }

        private (double left, double top, double right, double bottom)? GetShapeBounds(DrawableShape shape)
        {
            return shape switch
            {
                LineShape line => (
                    Math.Min(line.StartPoint.X, line.EndPoint.X),
                    Math.Min(line.StartPoint.Y, line.EndPoint.Y),
                    Math.Max(line.StartPoint.X, line.EndPoint.X),
                    Math.Max(line.StartPoint.Y, line.EndPoint.Y)
                ),
                RectangleShape rect => (
                    rect.TopLeft.X,
                    rect.TopLeft.Y,
                    rect.TopLeft.X + rect.Width,
                    rect.TopLeft.Y + rect.Height
                ),
                CircleShape circle => (
                    circle.Center.X - circle.Radius,
                    circle.Center.Y - circle.Radius,
                    circle.Center.X + circle.Radius,
                    circle.Center.Y + circle.Radius
                ),
                OvalShape oval => (
                    oval.Center.X - oval.RadiusX,
                    oval.Center.Y - oval.RadiusY,
                    oval.Center.X + oval.RadiusX,
                    oval.Center.Y + oval.RadiusY
                ),
                TriangleShape triangle => (
                    Math.Min(Math.Min(triangle.Point1.X, triangle.Point2.X), triangle.Point3.X),
                    Math.Min(Math.Min(triangle.Point1.Y, triangle.Point2.Y), triangle.Point3.Y),
                    Math.Max(Math.Max(triangle.Point1.X, triangle.Point2.X), triangle.Point3.X),
                    Math.Max(Math.Max(triangle.Point1.Y, triangle.Point2.Y), triangle.Point3.Y)
                ),
                PolygonShape polygon => (
                    polygon.Points.Min(p => p.X),
                    polygon.Points.Min(p => p.Y),
                    polygon.Points.Max(p => p.X),
                    polygon.Points.Max(p => p.Y)
                ),
                _ => null
            };
        }

        // ===== HIT TESTING =====

        private string? HitTestResizeHandle(Point point)
        {
            const double handleSize = 8;
            const double hitMargin = 4; // Extra margin for easier clicking
            
            if (ViewModel.SelectedShape == null) return null;

            var bounds = GetShapeBounds(ViewModel.SelectedShape);
            if (bounds == null) return null;

            var (left, top, right, bottom) = bounds.Value;

            var handles = new[]
            {
                ("TopLeft", left, top),
                ("Top", (left + right) / 2, top),
                ("TopRight", right, top),
                ("Right", right, (top + bottom) / 2),
                ("BottomRight", right, bottom),
                ("Bottom", (left + right) / 2, bottom),
                ("BottomLeft", left, bottom),
                ("Left", left, (top + bottom) / 2)
            };

            foreach (var (name, x, y) in handles)
            {
                var handleRect = new Rect(
                    x - handleSize / 2 - hitMargin,
                    y - handleSize / 2 - hitMargin,
                    handleSize + hitMargin * 2,
                    handleSize + hitMargin * 2
                );

                if (handleRect.Contains(point))
                {
                    return name;
                }
            }

            return null;
        }

        private DrawableShape? HitTestShape(Point point)
        {
            for (int i = ViewModel.Shapes.Count - 1; i >= 0; i--)
            {
                var shape = ViewModel.Shapes[i];
                if (IsPointInShape(point, shape))
                {
                    return shape;
                }
            }
            return null;
        }

        private bool IsPointInShape(Point point, DrawableShape shape)
        {
            const double hitMargin = 10;

            return shape switch
            {
                LineShape line => IsPointNearLine(point, line.StartPoint, line.EndPoint, hitMargin),
                RectangleShape rect => point.X >= rect.TopLeft.X - hitMargin && 
                                      point.X <= rect.TopLeft.X + rect.Width + hitMargin &&
                                      point.Y >= rect.TopLeft.Y - hitMargin && 
                                      point.Y <= rect.TopLeft.Y + rect.Height + hitMargin,
                CircleShape circle => Distance(point, circle.Center) <= circle.Radius + hitMargin,
                OvalShape oval => IsPointInEllipse(point, oval.Center, oval.RadiusX, oval.RadiusY, hitMargin),
                TriangleShape triangle => IsPointInPolygon(point, new[] { triangle.Point1, triangle.Point2, triangle.Point3 }),
                PolygonShape polygon => IsPointInPolygon(point, polygon.Points.ToArray()),
                _ => false
            };
        }

        private bool IsPointNearLine(Point point, Point lineStart, Point lineEnd, double margin)
        {
            var d = DistanceToLineSegment(point, lineStart, lineEnd);
            return d <= margin;
        }

        private double DistanceToLineSegment(Point point, Point lineStart, Point lineEnd)
        {
            var dx = lineEnd.X - lineStart.X;
            var dy = lineEnd.Y - lineStart.Y;
            if (dx == 0 && dy == 0) return Distance(point, lineStart);

            var t = Math.Max(0, Math.Min(1, ((point.X - lineStart.X) * dx + (point.Y - lineStart.Y) * dy) / (dx * dx + dy * dy)));
            var projectionX = lineStart.X + t * dx;
            var projectionY = lineStart.Y + t * dy;

            return Distance(point, new Point(projectionX, projectionY));
        }

        private double Distance(Point p1, Point p2)
        {
            var dx = p1.X - p2.X;
            var dy = p1.Y - p2.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        private bool IsPointInEllipse(Point point, Point center, double radiusX, double radiusY, double margin)
        {
            var dx = (point.X - center.X) / (radiusX + margin);
            var dy = (point.Y - center.Y) / (radiusY + margin);
            return dx * dx + dy * dy <= 1;
        }

        private bool IsPointInPolygon(Point point, Point[] vertices)
        {
            bool inside = false;
            int j = vertices.Length - 1;
            for (int i = 0; i < vertices.Length; i++)
            {
                if ((vertices[i].Y > point.Y) != (vertices[j].Y > point.Y) &&
                    point.X < (vertices[j].X - vertices[i].X) * (point.Y - vertices[i].Y) / (vertices[j].Y - vertices[i].Y) + vertices[i].X)
                {
                    inside = !inside;
                }
                j = i;
            }
            return inside;
        }

        // ===== SHAPE MOVEMENT =====

        private DrawableShape CloneShape(DrawableShape shape)
        {
            return shape switch
            {
                LineShape line => new LineShape
                {
                    StartPoint = line.StartPoint,
                    EndPoint = line.EndPoint,
                    StrokeColor = line.StrokeColor,
                    StrokeThickness = line.StrokeThickness,
                    StrokeStyle = line.StrokeStyle
                },
                RectangleShape rect => new RectangleShape
                {
                    TopLeft = rect.TopLeft,
                    Width = rect.Width,
                    Height = rect.Height,
                    StrokeColor = rect.StrokeColor,
                    StrokeThickness = rect.StrokeThickness,
                    StrokeStyle = rect.StrokeStyle,
                    FillColor = rect.FillColor
                },
                CircleShape circle => new CircleShape
                {
                    Center = circle.Center,
                    Radius = circle.Radius,
                    StrokeColor = circle.StrokeColor,
                    StrokeThickness = circle.StrokeThickness,
                    StrokeStyle = circle.StrokeStyle,
                    FillColor = circle.FillColor
                },
                OvalShape oval => new OvalShape
                {
                    Center = oval.Center,
                    RadiusX = oval.RadiusX,
                    RadiusY = oval.RadiusY,
                    StrokeColor = oval.StrokeColor,
                    StrokeThickness = oval.StrokeThickness,
                    StrokeStyle = oval.StrokeStyle,
                    FillColor = oval.FillColor
                },
                TriangleShape triangle => new TriangleShape
                {
                    Point1 = triangle.Point1,
                    Point2 = triangle.Point2,
                    Point3 = triangle.Point3,
                    StrokeColor = triangle.StrokeColor,
                    StrokeThickness = triangle.StrokeThickness,
                    StrokeStyle = triangle.StrokeStyle,
                    FillColor = triangle.FillColor
                },
                PolygonShape polygon => new PolygonShape
                {
                    Points = new List<Point>(polygon.Points),
                    StrokeColor = polygon.StrokeColor,
                    StrokeThickness = polygon.StrokeThickness,
                    StrokeStyle = polygon.StrokeStyle,
                    FillColor = polygon.FillColor
                },
                _ => throw new NotSupportedException($"Shape type {shape.GetType().Name} not supported")
            };
        }

        private void ResizeShape(DrawableShape currentShape, DrawableShape originalShape, Point startPoint, Point currentPoint, string handle)
        {
            var deltaX = currentPoint.X - startPoint.X;
            var deltaY = currentPoint.Y - startPoint.Y;

            switch (currentShape)
            {
                case LineShape line when originalShape is LineShape origLine:
                    ResizeLine(line, origLine, deltaX, deltaY, handle);
                    break;

                case RectangleShape rect when originalShape is RectangleShape origRect:
                    ResizeRectangle(rect, origRect, deltaX, deltaY, handle);
                    break;

                case CircleShape circle when originalShape is CircleShape origCircle:
                    ResizeCircle(circle, origCircle, deltaX, deltaY, handle);
                    break;

                case OvalShape oval when originalShape is OvalShape origOval:
                    ResizeOval(oval, origOval, deltaX, deltaY, handle);
                    break;

                case TriangleShape triangle when originalShape is TriangleShape origTriangle:
                    ResizeTriangle(triangle, origTriangle, deltaX, deltaY, handle);
                    break;

                case PolygonShape polygon when originalShape is PolygonShape origPolygon:
                    ResizePolygon(polygon, origPolygon, deltaX, deltaY, handle);
                    break;
            }
        }

        private void ResizeLine(LineShape line, LineShape original, double deltaX, double deltaY, string handle)
        {
            switch (handle)
            {
                case "TopLeft":
                case "Top":
                case "Left":
                    line.StartPoint = new Point(original.StartPoint.X + deltaX, original.StartPoint.Y + deltaY);
                    break;
                case "BottomRight":
                case "Bottom":
                case "Right":
                    line.EndPoint = new Point(original.EndPoint.X + deltaX, original.EndPoint.Y + deltaY);
                    break;
            }
        }

        private void ResizeRectangle(RectangleShape rect, RectangleShape original, double deltaX, double deltaY, string handle)
        {
            var origRight = original.TopLeft.X + original.Width;
            var origBottom = original.TopLeft.Y + original.Height;

            switch (handle)
            {
                case "TopLeft":
                    rect.TopLeft = new Point(original.TopLeft.X + deltaX, original.TopLeft.Y + deltaY);
                    rect.Width = Math.Max(10, origRight - rect.TopLeft.X);
                    rect.Height = Math.Max(10, origBottom - rect.TopLeft.Y);
                    break;
                case "Top":
                    rect.TopLeft = new Point(original.TopLeft.X, original.TopLeft.Y + deltaY);
                    rect.Height = Math.Max(10, origBottom - rect.TopLeft.Y);
                    break;
                case "TopRight":
                    rect.TopLeft = new Point(original.TopLeft.X, original.TopLeft.Y + deltaY);
                    rect.Width = Math.Max(10, original.Width + deltaX);
                    rect.Height = Math.Max(10, origBottom - rect.TopLeft.Y);
                    break;
                case "Right":
                    rect.Width = Math.Max(10, original.Width + deltaX);
                    break;
                case "BottomRight":
                    rect.Width = Math.Max(10, original.Width + deltaX);
                    rect.Height = Math.Max(10, original.Height + deltaY);
                    break;
                case "Bottom":
                    rect.Height = Math.Max(10, original.Height + deltaY);
                    break;
                case "BottomLeft":
                    rect.TopLeft = new Point(original.TopLeft.X + deltaX, original.TopLeft.Y);
                    rect.Width = Math.Max(10, origRight - rect.TopLeft.X);
                    rect.Height = Math.Max(10, original.Height + deltaY);
                    break;
                case "Left":
                    rect.TopLeft = new Point(original.TopLeft.X + deltaX, original.TopLeft.Y);
                    rect.Width = Math.Max(10, origRight - rect.TopLeft.X);
                    break;
            }
        }

        private void ResizeCircle(CircleShape circle, CircleShape original, double deltaX, double deltaY, string handle)
        {
            // For circle, maintain aspect ratio
            var delta = Math.Max(Math.Abs(deltaX), Math.Abs(deltaY));
            if (deltaX < 0 || deltaY < 0) delta = -delta;

            circle.Radius = Math.Max(5, original.Radius + delta);
        }

        private void ResizeOval(OvalShape oval, OvalShape original, double deltaX, double deltaY, string handle)
        {
            switch (handle)
            {
                case "TopLeft":
                case "BottomLeft":
                case "Left":
                    oval.RadiusX = Math.Max(5, original.RadiusX - deltaX);
                    break;
                case "TopRight":
                case "BottomRight":
                case "Right":
                    oval.RadiusX = Math.Max(5, original.RadiusX + deltaX);
                    break;
            }

            switch (handle)
            {
                case "TopLeft":
                case "TopRight":
                case "Top":
                    oval.RadiusY = Math.Max(5, original.RadiusY - deltaY);
                    break;
                case "BottomLeft":
                case "BottomRight":
                case "Bottom":
                    oval.RadiusY = Math.Max(5, original.RadiusY + deltaY);
                    break;
            }
        }

        private void ResizeTriangle(TriangleShape triangle, TriangleShape original, double deltaX, double deltaY, string handle)
        {
            // Scale triangle from bounds
            var origBounds = GetShapeBounds(original);
            if (origBounds == null) return;

            var (left, top, right, bottom) = origBounds.Value;
            var width = right - left;
            var height = bottom - top;

            double scaleX = 1.0, scaleY = 1.0;
            double pivotX = left, pivotY = top;

            switch (handle)
            {
                case "TopLeft":
                    scaleX = Math.Max(0.1, (width - deltaX) / width);
                    scaleY = Math.Max(0.1, (height - deltaY) / height);
                    pivotX = right;
                    pivotY = bottom;
                    break;
                case "Top":
                    scaleY = Math.Max(0.1, (height - deltaY) / height);
                    pivotY = bottom;
                    break;
                case "TopRight":
                    scaleX = Math.Max(0.1, (width + deltaX) / width);
                    scaleY = Math.Max(0.1, (height - deltaY) / height);
                    pivotX = left;
                    pivotY = bottom;
                    break;
                case "Right":
                    scaleX = Math.Max(0.1, (width + deltaX) / width);
                    pivotX = left;
                    break;
                case "BottomRight":
                    scaleX = Math.Max(0.1, (width + deltaX) / width);
                    scaleY = Math.Max(0.1, (height + deltaY) / height);
                    pivotX = left;
                    pivotY = top;
                    break;
                case "Bottom":
                    scaleY = Math.Max(0.1, (height + deltaY) / height);
                    pivotY = top;
                    break;
                case "BottomLeft":
                    scaleX = Math.Max(0.1, (width - deltaX) / width);
                    scaleY = Math.Max(0.1, (height + deltaY) / height);
                    pivotX = right;
                    pivotY = top;
                    break;
                case "Left":
                    scaleX = Math.Max(0.1, (width - deltaX) / width);
                    pivotX = right;
                    break;
            }

            triangle.Point1 = ScalePoint(original.Point1, pivotX, pivotY, scaleX, scaleY);
            triangle.Point2 = ScalePoint(original.Point2, pivotX, pivotY, scaleX, scaleY);
            triangle.Point3 = ScalePoint(original.Point3, pivotX, pivotY, scaleX, scaleY);
        }

        private void ResizePolygon(PolygonShape polygon, PolygonShape original, double deltaX, double deltaY, string handle)
        {
            // Scale polygon from bounds
            var origBounds = GetShapeBounds(original);
            if (origBounds == null) return;

            var (left, top, right, bottom) = origBounds.Value;
            var width = right - left;
            var height = bottom - top;

            double scaleX = 1.0, scaleY = 1.0;
            double pivotX = left, pivotY = top;

            switch (handle)
            {
                case "TopLeft":
                    scaleX = Math.Max(0.1, (width - deltaX) / width);
                    scaleY = Math.Max(0.1, (height - deltaY) / height);
                    pivotX = right;
                    pivotY = bottom;
                    break;
                case "Top":
                    scaleY = Math.Max(0.1, (height - deltaY) / height);
                    pivotY = bottom;
                    break;
                case "TopRight":
                    scaleX = Math.Max(0.1, (width + deltaX) / width);
                    scaleY = Math.Max(0.1, (height - deltaY) / height);
                    pivotX = left;
                    pivotY = bottom;
                    break;
                case "Right":
                    scaleX = Math.Max(0.1, (width + deltaX) / width);
                    pivotX = left;
                    break;
                case "BottomRight":
                    scaleX = Math.Max(0.1, (width + deltaX) / width);
                    scaleY = Math.Max(0.1, (height + deltaY) / height);
                    pivotX = left;
                    pivotY = top;
                    break;
                case "Bottom":
                    scaleY = Math.Max(0.1, (height + deltaY) / height);
                    pivotY = top;
                    break;
                case "BottomLeft":
                    scaleX = Math.Max(0.1, (width - deltaX) / width);
                    scaleY = Math.Max(0.1, (height + deltaY) / height);
                    pivotX = right;
                    pivotY = top;
                    break;
                case "Left":
                    scaleX = Math.Max(0.1, (width - deltaX) / width);
                    pivotX = right;
                    break;
            }

            polygon.Points.Clear();
            foreach (var point in original.Points)
            {
                polygon.Points.Add(ScalePoint(point, pivotX, pivotY, scaleX, scaleY));
            }
        }

        private Point ScalePoint(Point point, double pivotX, double pivotY, double scaleX, double scaleY)
        {
            return new Point(
                pivotX + (point.X - pivotX) * scaleX,
                pivotY + (point.Y - pivotY) * scaleY
            );
        }

        private void MoveShape(DrawableShape shape, Point delta)
        {
            switch (shape)
            {
                case LineShape line:
                    line.StartPoint = new Point(line.StartPoint.X + delta.X, line.StartPoint.Y + delta.Y);
                    line.EndPoint = new Point(line.EndPoint.X + delta.X, line.EndPoint.Y + delta.Y);
                    break;

                case RectangleShape rect:
                    rect.TopLeft = new Point(rect.TopLeft.X + delta.X, rect.TopLeft.Y + delta.Y);
                    break;

                case CircleShape circle:
                    circle.Center = new Point(circle.Center.X + delta.X, circle.Center.Y + delta.Y);
                    break;

                case OvalShape oval:
                    oval.Center = new Point(oval.Center.X + delta.X, oval.Center.Y + delta.Y);
                    break;

                case TriangleShape triangle:
                    triangle.Point1 = new Point(triangle.Point1.X + delta.X, triangle.Point1.Y + delta.Y);
                    triangle.Point2 = new Point(triangle.Point2.X + delta.X, triangle.Point2.Y + delta.Y);
                    triangle.Point3 = new Point(triangle.Point3.X + delta.X, triangle.Point3.Y + delta.Y);
                    break;

                case PolygonShape polygon:
                    for (int i = 0; i < polygon.Points.Count; i++)
                    {
                        var p = polygon.Points[i];
                        polygon.Points[i] = new Point(p.X + delta.X, p.Y + delta.Y);
                    }
                    break;
            }
        }

        // ===== SHAPE CREATION =====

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

            CanvasControl.SetLeft(rect, shape.TopLeft.X);
            CanvasControl.SetTop(rect, shape.TopLeft.Y);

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

            CanvasControl.SetLeft(ellipse, center.X - radiusX);
            CanvasControl.SetTop(ellipse, center.Y - radiusY);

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

        // ===== HELPERS =====

        private SolidColorBrush GetBrush(string colorHex)
        {
            try
            {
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

        private Windows.UI.Color ColorFromHex(string colorHex)
        {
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
                return Windows.UI.Color.FromArgb(255, 0, 0, 0);
            }

            return Windows.UI.Color.FromArgb(a, r, g, b);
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
            // Binding already handles the value update
        }

        private void StrokeColorPicker_Loaded(object sender, RoutedEventArgs e)
        {
            // Initialize toolbar stroke color picker with ViewModel value
            if (sender is ColorPicker picker)
            {
                try
                {
                    var strokeColor = ColorFromHex(ViewModel.StrokeColor);
                    picker.Color = strokeColor;
                    System.Diagnostics.Debug.WriteLine($">>> Initialized toolbar stroke color picker with: {ViewModel.StrokeColor}");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($">>> Error initializing toolbar stroke color: {ex.Message}");
                }
            }
        }

        private void StrokeColorPicker_ColorChanged(ColorPicker sender, ColorChangedEventArgs args)
        {
            var color = args.NewColor;
            ViewModel.StrokeColor = $"#{color.R:X2}{color.G:X2}{color.B:X2}";
        }

        private void FillColorPicker_Loaded(object sender, RoutedEventArgs e)
        {
            // Initialize toolbar fill color picker with ViewModel value
            if (sender is ColorPicker picker)
            {
                try
                {
                    var fillColor = ColorFromHex(ViewModel.FillColor);
                    picker.Color = fillColor;
                    System.Diagnostics.Debug.WriteLine($">>> Initialized toolbar fill color picker with: {ViewModel.FillColor}");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($">>> Error initializing toolbar fill color: {ex.Message}");
                }
            }
        }

        private void FillColorPicker_ColorChanged(ColorPicker sender, ColorChangedEventArgs args)
        {
            var color = args.NewColor;
            ViewModel.FillColor = $"#{color.R:X2}{color.G:X2}{color.B:X2}";
        }

        // ===== TEMPLATE MANAGEMENT =====

        private async void SaveAsTemplate_Click(object sender, RoutedEventArgs e)
        {
            if (ViewModel.SelectedShape == null) return;

            var nameBox = new TextBox
            {
                Header = "Template Name",
                PlaceholderText = "Enter template name...",
                Text = $"{ViewModel.SelectedShape.Type} Template"
            };

            var descBox = new TextBox
            {
                Header = "Description (optional)",
                PlaceholderText = "Enter description...",
                AcceptsReturn = true,
                TextWrapping = TextWrapping.Wrap,
                Height = 80
            };

            var stack = new StackPanel { Spacing = 12 };
            stack.Children.Add(nameBox);
            stack.Children.Add(descBox);

            var dialog = new ContentDialog
            {
                Title = "Save as Template",
                Content = stack,
                PrimaryButtonText = "Save",
                CloseButtonText = "Cancel",
                DefaultButton = ContentDialogButton.Primary,
                XamlRoot = this.XamlRoot
            };

            if (await dialog.ShowAsync() == ContentDialogResult.Primary)
            {
                if (string.IsNullOrWhiteSpace(nameBox.Text)) return;
                
                try
                {
                    var templateService = App.GetService<Services.Template.ITemplateService>();
                    var profileService = App.GetService<Services.Profile.IProfileService>();
                    var activeProfile = await profileService.GetActiveProfileAsync();
                    if (activeProfile == null) return;
                    
                    var shape = new Models.Shape
                    {
                        Type = ViewModel.SelectedShape.Type,
                        StrokeColor = ViewModel.SelectedShape.StrokeColor,
                        StrokeThickness = ViewModel.SelectedShape.StrokeThickness,
                        StrokeStyle = ViewModel.SelectedShape.StrokeStyle,
                        FillColor = ViewModel.SelectedShape.FillColor
                    };
                    
                    var data = new Dictionary<string, object>();
                    switch (ViewModel.SelectedShape)
                    {
                        case LineShape line:
                            data["StartX"] = line.StartPoint.X;
                            data["StartY"] = line.StartPoint.Y;
                            data["EndX"] = line.EndPoint.X;
                            data["EndY"] = line.EndPoint.Y;
                            break;
                        case RectangleShape rect:
                            data["X"] = rect.TopLeft.X;
                            data["Y"] = rect.TopLeft.Y;
                            data["Width"] = rect.Width;
                            data["Height"] = rect.Height;
                            break;
                        case CircleShape circle:
                            data["CenterX"] = circle.Center.X;
                            data["CenterY"] = circle.Center.Y;
                            data["Radius"] = circle.Radius;
                            break;
                        case OvalShape oval:
                            data["CenterX"] = oval.Center.X;
                            data["CenterY"] = oval.Center.Y;
                            data["RadiusX"] = oval.RadiusX;
                            data["RadiusY"] = oval.RadiusY;
                            break;
                        case TriangleShape triangle:
                            data["Point1X"] = triangle.Point1.X;
                            data["Point1Y"] = triangle.Point1.Y;
                            data["Point2X"] = triangle.Point2.X;
                            data["Point2Y"] = triangle.Point2.Y;
                            data["Point3X"] = triangle.Point3.X;
                            data["Point3Y"] = triangle.Point3.Y;
                            break;
                        case PolygonShape polygon:
                            var points = new List<object>();
                            foreach (var point in polygon.Points)
                            {
                                points.Add(new { X = point.X, Y = point.Y });
                            }
                            data["Points"] = points;
                            break;
                    }
                    
                    shape.GeometryData = System.Text.Json.JsonSerializer.Serialize(data);
                    await templateService.SaveShapeAsTemplateAsync(shape, nameBox.Text.Trim(), descBox.Text.Trim(), activeProfile.Id);
                    
                    await new ContentDialog { Title = "Success", Content = "Template saved successfully!", CloseButtonText = "OK", XamlRoot = this.XamlRoot }.ShowAsync();
                }
                catch (Exception ex)
                {
                    await new ContentDialog { Title = "Error", Content = $"Failed: {ex.Message}", CloseButtonText = "OK", XamlRoot = this.XamlRoot }.ShowAsync();
                }
            }
        }

        private async void InsertTemplate_Click(object sender, RoutedEventArgs e)
        {
            if (ViewModel.CurrentCanvas == null) return;

            try
            {
                var templateService = App.GetService<Services.Template.ITemplateService>();
                var profileService = App.GetService<Services.Profile.IProfileService>();
                var activeProfile = await profileService.GetActiveProfileAsync();
                if (activeProfile == null) return;

                var templates = await templateService.GetAllTemplatesAsync(activeProfile.Id);
                
                if (templates == null || templates.Count == 0)
                {
                    await new ContentDialog 
                    { 
                        Title = "No Templates", 
                        Content = "You haven't saved any templates yet. Select a shape and click 'Save as Template' to create one.", 
                        CloseButtonText = "OK", 
                        XamlRoot = this.XamlRoot 
                    }.ShowAsync();
                    return;
                }

                // Create ListView for template selection
                var listView = new ListView
                {
                    ItemsSource = templates,
                    SelectionMode = ListViewSelectionMode.Single,
                    MaxHeight = 400
                };

                listView.ItemTemplate = (DataTemplate)XamlReader.Load(@"
                    <DataTemplate xmlns=""http://schemas.microsoft.com/winfx/2006/xaml/presentation""
                                  xmlns:x=""http://schemas.microsoft.com/winfx/2006/xaml""
                                  xmlns:models=""using:BTCN.Models"">
                        <Grid Padding=""12"" ColumnSpacing=""12"">
                            <Grid.ColumnDefinitions>
                                <ColumnDefinition Width=""Auto""/>
                                <ColumnDefinition Width=""*""/>
                                <ColumnDefinition Width=""Auto""/>
                            </Grid.ColumnDefinitions>
                            
                            <Border Grid.Column=""0""
                                    Width=""40"" Height=""40""
                                    Background=""{ThemeResource AccentFillColorDefaultBrush}""
                                    CornerRadius=""20"">
                                <FontIcon Glyph=""&#xE74E;"" FontSize=""20"" Foreground=""White""/>
                            </Border>
                            
                            <StackPanel Grid.Column=""1"" Spacing=""4"" VerticalAlignment=""Center"">
                                <TextBlock Text=""{Binding Name}"" FontWeight=""SemiBold""/>
                                <TextBlock Text=""{Binding Description}"" 
                                           Foreground=""{ThemeResource TextFillColorSecondaryBrush}""
                                           FontSize=""12"" TextTrimming=""CharacterEllipsis""/>
                                <StackPanel Orientation=""Horizontal"" Spacing=""8"">
                                    <TextBlock FontSize=""11"" Foreground=""{ThemeResource TextFillColorSecondaryBrush}"">
                                        <Run Text=""Used ""/>
                                        <Run Text=""{Binding UsageCount}""/>
                                        <Run Text="" times""/>
                                    </TextBlock>
                                </StackPanel>
                            </StackPanel>
                            
                            <FontIcon Grid.Column=""2"" Glyph=""&#xE76C;"" 
                                      FontSize=""16""
                                      Foreground=""{ThemeResource TextFillColorTertiaryBrush}""/>
                        </Grid>
                    </DataTemplate>
                ");

                var dialog = new ContentDialog
                {
                    Title = "Insert Template",
                    Content = listView,
                    PrimaryButtonText = "Insert",
                    CloseButtonText = "Cancel",
                    DefaultButton = ContentDialogButton.Primary,
                    XamlRoot = this.XamlRoot
                };

                var result = await dialog.ShowAsync();
                if (result == ContentDialogResult.Primary && listView.SelectedItem is Models.Template selectedTemplate)
                {
                    await InsertTemplateIntoCanvas(selectedTemplate);
                    
                    // Increment usage count
                    await templateService.IncrementUsageCountAsync(selectedTemplate.Id);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading templates: {ex.Message}");
                await new ContentDialog { Title = "Error", Content = $"Failed to load templates: {ex.Message}", CloseButtonText = "OK", XamlRoot = this.XamlRoot }.ShowAsync();
            }
        }

        private async System.Threading.Tasks.Task InsertTemplateIntoCanvas(Models.Template template)
        {
            try
            {
                // Template has Shapes collection - get first shape
                if (template.Shapes == null || template.Shapes.Count == 0)
                {
                    await new ContentDialog { Title = "Error", Content = "Template has no shape data", CloseButtonText = "OK", XamlRoot = this.XamlRoot }.ShowAsync();
                    return;
                }

                var shape = template.Shapes.First();
                
                // Deserialize geometry data
                var data = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, System.Text.Json.JsonElement>>(shape.GeometryData);
                if (data == null) return;

                // Calculate center position for insertion
                var centerX = ViewModel.CurrentCanvas.Width / 2;
                var centerY = ViewModel.CurrentCanvas.Height / 2;

                DrawableShape? newShape = shape.Type switch
                {
                    "Line" => new LineShape
                    {
                        StartPoint = new Point(centerX - 50, centerY),
                        EndPoint = new Point(centerX + 50, centerY),
                        StrokeColor = shape.StrokeColor,
                        StrokeThickness = shape.StrokeThickness,
                        StrokeStyle = shape.StrokeStyle
                    },
                    "Rectangle" => new RectangleShape
                    {
                        TopLeft = new Point(centerX - data["Width"].GetDouble() / 2, centerY - data["Height"].GetDouble() / 2),
                        Width = data["Width"].GetDouble(),
                        Height = data["Height"].GetDouble(),
                        StrokeColor = shape.StrokeColor,
                        StrokeThickness = shape.StrokeThickness,
                        StrokeStyle = shape.StrokeStyle,
                        FillColor = shape.FillColor
                    },
                    "Circle" => new CircleShape
                    {
                        Center = new Point(centerX, centerY),
                        Radius = data["Radius"].GetDouble(),
                        StrokeColor = shape.StrokeColor,
                        StrokeThickness = shape.StrokeThickness,
                        StrokeStyle = shape.StrokeStyle,
                        FillColor = shape.FillColor
                    },
                    "Oval" => new OvalShape
                    {
                        Center = new Point(centerX, centerY),
                        RadiusX = data["RadiusX"].GetDouble(),
                        RadiusY = data["RadiusY"].GetDouble(),
                        StrokeColor = shape.StrokeColor,
                        StrokeThickness = shape.StrokeThickness,
                        StrokeStyle = shape.StrokeStyle,
                        FillColor = shape.FillColor
                    },
                    "Triangle" => new TriangleShape
                    {
                        Point1 = new Point(centerX + data["Point1X"].GetDouble() - 100, centerY + data["Point1Y"].GetDouble() - 100),
                        Point2 = new Point(centerX + data["Point2X"].GetDouble() - 100, centerY + data["Point2Y"].GetDouble() - 100),
                        Point3 = new Point(centerX + data["Point3X"].GetDouble() - 100, centerY + data["Point3Y"].GetDouble() - 100),
                        StrokeColor = shape.StrokeColor,
                        StrokeThickness = shape.StrokeThickness,
                        StrokeStyle = shape.StrokeStyle,
                        FillColor = shape.FillColor
                    },
                    "Polygon" => CreatePolygonFromTemplate(data, centerX, centerY, shape),
                    _ => null
                };

                if (newShape != null)
                {
                    // Add to ViewModel shapes collection
                    ViewModel.Shapes.Add(newShape);
                    
                    // Save to database using SaveShapeAsync
                    var drawingService = App.GetService<Services.Drawing.IDrawingService>();
                    await drawingService.SaveShapeAsync(ViewModel.CurrentCanvas.Id, newShape);
                    
                    RenderShapes();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error inserting template: {ex.Message}");
                await new ContentDialog { Title = "Error", Content = $"Failed to insert template: {ex.Message}", CloseButtonText = "OK", XamlRoot = this.XamlRoot }.ShowAsync();
            }
        }

        private PolygonShape CreatePolygonFromTemplate(Dictionary<string, System.Text.Json.JsonElement> data, double centerX, double centerY, Models.Shape shape)
        {
            var polygon = new PolygonShape
            {
                StrokeColor = shape.StrokeColor,
                StrokeThickness = shape.StrokeThickness,
                StrokeStyle = shape.StrokeStyle,
                FillColor = shape.FillColor,
                Points = new List<Point>()
            };

            var pointsArray = data["Points"].EnumerateArray();
            foreach (var pointElement in pointsArray)
            {
                var x = pointElement.GetProperty("X").GetDouble();
                var y = pointElement.GetProperty("Y").GetDouble();
                polygon.Points.Add(new Point(centerX + x - 100, centerY + y - 100));
            }

            return polygon;
        }
    }
}
