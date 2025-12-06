using BTCN.Models;
using BTCN.Models.Drawing;
using BTCN.Services.Drawing;
using BTCN.Services.Profile;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Windows.Foundation;

namespace BTCN.ViewModels
{
    /// <summary>
    /// ViewModel for Drawing Page
    /// </summary>
    public partial class DrawingViewModel : BaseViewModel
    {
        private readonly IDrawingService _drawingService;
        private readonly IProfileService _profileService;

        [ObservableProperty]
        private Canvas _currentCanvas = new Canvas 
        { 
            Name = "New Canvas",
            Width = 1000,
            Height = 800,
            BackgroundColor = "#FFFFFF",
            ProfileId = 1
        };

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(ShowDrawingArea))]
        private bool _showCanvasPicker = true;

        public bool ShowDrawingArea => !ShowCanvasPicker && CurrentCanvas != null && CurrentCanvas.Id > 0;

        [ObservableProperty]
        private string _currentTool = Helpers.Constants.DrawingTools.Select;

        [ObservableProperty]
        private string _strokeColor = "#000000";

        [ObservableProperty]
        private double _strokeThickness = 2.0;

        [ObservableProperty]
        private string _strokeStyle = Helpers.Constants.StrokeStyles.Solid;

        [ObservableProperty]
        private string? _fillColor;

        [ObservableProperty]
        private bool _hasFill;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(DeleteShapeCommand))]
        private DrawableShape? _selectedShape;

        [ObservableProperty]
        private ObservableCollection<DrawableShape> _shapes = new();

        [ObservableProperty]
        private string _saveMessage = string.Empty;

        [ObservableProperty]
        private bool _showSaveMessage;

        // Drawing state
        private Point _startPoint;
        private DrawableShape? _currentDrawingShape;

        public DrawingViewModel(IDrawingService drawingService, IProfileService profileService)
        {
            _drawingService = drawingService;
            _profileService = profileService;
            Title = "Drawing";
        }

        // Polygon/Triangle drawing state
        private List<Point> _polygonPoints = new();
        private int _requiredPoints = 0;

        /// <summary>
        /// Initialize with active profile settings
        /// </summary>
        [RelayCommand]
        private async Task InitializeAsync()
        {
            try
            {
                IsBusy = true;

                // Get active profile
                var activeProfile = await _profileService.GetActiveProfileAsync();
                if (activeProfile != null)
                {
                    StrokeColor = activeProfile.DefaultStrokeColor;
                    StrokeThickness = activeProfile.DefaultStrokeThickness;
                    StrokeStyle = activeProfile.DefaultStrokeStyle;

                    // Create new canvas
                    CurrentCanvas = new Canvas
                    {
                        Name = $"Canvas {DateTime.Now:yyyy-MM-dd HH:mm}",
                        Width = activeProfile.DefaultCanvasWidth,
                        Height = activeProfile.DefaultCanvasHeight,
                        BackgroundColor = activeProfile.DefaultCanvasBackground,
                        ProfileId = activeProfile.Id
                    };

                    var created = await _drawingService.CreateCanvasAsync(CurrentCanvas);
                    if (created != null)
                    {
                        CurrentCanvas = created;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error initializing drawing: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        /// <summary>
        /// Load existing canvas by ID
        /// </summary>
        private async Task LoadCanvasAsync(int canvasId)
        {
            try
            {
                IsBusy = true;
                
                System.Diagnostics.Debug.WriteLine($">>> Loading canvas ID: {canvasId}");

                // Load canvas from database
                var canvas = await _drawingService.GetCanvasAsync(canvasId);
                if (canvas != null)
                {
                    CurrentCanvas = canvas;
                    ShowCanvasPicker = false; // Hide picker, show drawing area
                    System.Diagnostics.Debug.WriteLine($">>> Canvas loaded: {canvas.Name}");

                    // Load shapes for this canvas
                    var shapes = await _drawingService.GetShapesForCanvasAsync(canvasId);
                    System.Diagnostics.Debug.WriteLine($">>> Found {shapes.Count} shapes");

                    Shapes.Clear();
                    foreach (var shape in shapes)
                    {
                        Shapes.Add(shape);
                        System.Diagnostics.Debug.WriteLine($">>> Added shape: {shape.GetType().Name}");
                    }
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($">>> Canvas not found!");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading canvas: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        /// <summary>
        /// Load canvas - public method for external calls
        /// </summary>
        public async Task LoadCanvasAsync(Canvas canvas)
        {
            CurrentCanvas = canvas;
            ShowCanvasPicker = false;
            await LoadCanvasAsync(canvas.Id);
        }

        /// <summary>
        /// Go back to canvas picker
        /// </summary>
        [RelayCommand]
        private void BackToCanvasPicker()
        {
            ShowCanvasPicker = true;
            Shapes.Clear();
            SelectedShape = null;
        }

        /// <summary>
        /// Select a tool
        /// </summary>
        [RelayCommand]
        private void SelectTool(string tool)
        {
            CurrentTool = tool;
            SelectedShape = null;
        }

        /// <summary>
        /// Start drawing
        /// </summary>
        public void StartDrawing(Point point)
        {
            _startPoint = point;

            if (CurrentTool == Helpers.Constants.DrawingTools.Select)
            {
                // TODO: Implement selection
                return;
            }

            // Handle Triangle - requires 3 clicks
            if (CurrentTool == Helpers.Constants.DrawingTools.Triangle)
            {
                _polygonPoints.Add(point);
                
                if (_polygonPoints.Count == 1)
                {
                    // First point - create preview shape
                    _currentDrawingShape = new TriangleShape
                    {
                        Point1 = point,
                        Point2 = point,
                        Point3 = point,
                        StrokeColor = StrokeColor,
                        StrokeThickness = StrokeThickness,
                        StrokeStyle = StrokeStyle,
                        FillColor = HasFill ? FillColor : null
                    };
                    Shapes.Add(_currentDrawingShape);
                }
                else if (_polygonPoints.Count == 2)
                {
                    // Second point - update preview
                    if (_currentDrawingShape is TriangleShape triangle)
                    {
                        triangle.Point2 = point;
                    }
                }
                else if (_polygonPoints.Count == 3)
                {
                    // Third point - finish
                    if (_currentDrawingShape is TriangleShape triangle)
                    {
                        triangle.Point3 = point;
                    }
                    // Will be saved in EndDrawingAsync
                }
                return;
            }

            // Handle Polygon - multiple clicks
            if (CurrentTool == Helpers.Constants.DrawingTools.Polygon)
            {
                _polygonPoints.Add(point);
                
                if (_polygonPoints.Count == 1)
                {
                    // First point - create shape with first point + preview point
                    _currentDrawingShape = new PolygonShape
                    {
                        Points = new List<Point> { point, point }, // Clicked point + preview
                        StrokeColor = StrokeColor,
                        StrokeThickness = StrokeThickness,
                        StrokeStyle = StrokeStyle,
                        FillColor = HasFill ? FillColor : null
                    };
                    Shapes.Add(_currentDrawingShape);
                }
                else
                {
                    // Subsequent points - add to polygon (but keep last point as preview)
                    if (_currentDrawingShape is PolygonShape polygon)
                    {
                        // Insert new point before the preview point (which is always last)
                        polygon.Points.Insert(polygon.Points.Count - 1, point);
                    }
                }
                return;
            }

            // Create new shape based on current tool (for drag-based shapes)
            _currentDrawingShape = CurrentTool switch
            {
                Helpers.Constants.DrawingTools.Line => new LineShape
                {
                    StartPoint = point,
                    EndPoint = point,
                    StrokeColor = StrokeColor,
                    StrokeThickness = StrokeThickness,
                    StrokeStyle = StrokeStyle
                },
                Helpers.Constants.DrawingTools.Rectangle => new RectangleShape
                {
                    TopLeft = point,
                    Width = 0,
                    Height = 0,
                    StrokeColor = StrokeColor,
                    StrokeThickness = StrokeThickness,
                    StrokeStyle = StrokeStyle,
                    FillColor = HasFill ? FillColor : null
                },
                Helpers.Constants.DrawingTools.Circle => new CircleShape
                {
                    Center = point,
                    Radius = 0,
                    StrokeColor = StrokeColor,
                    StrokeThickness = StrokeThickness,
                    StrokeStyle = StrokeStyle,
                    FillColor = HasFill ? FillColor : null
                },
                Helpers.Constants.DrawingTools.Oval => new OvalShape
                {
                    Center = point,
                    RadiusX = 0,
                    RadiusY = 0,
                    StrokeColor = StrokeColor,
                    StrokeThickness = StrokeThickness,
                    StrokeStyle = StrokeStyle,
                    FillColor = HasFill ? FillColor : null
                },
                _ => null
            };

            if (_currentDrawingShape != null)
            {
                Shapes.Add(_currentDrawingShape);
            }
        }

        /// <summary>
        /// Update drawing
        /// </summary>
        public void UpdateDrawing(Point point)
        {
            if (_currentDrawingShape == null) return;

            // Handle Triangle preview (update last point)
            if (CurrentTool == Helpers.Constants.DrawingTools.Triangle && _currentDrawingShape is TriangleShape trianglePreview)
            {
                if (_polygonPoints.Count == 1)
                {
                    trianglePreview.Point2 = point;
                    trianglePreview.Point3 = point;
                }
                else if (_polygonPoints.Count == 2)
                {
                    trianglePreview.Point3 = point;
                }
                return;
            }

            // Handle Polygon preview (update ONLY the preview point, don't add new)
            if (CurrentTool == Helpers.Constants.DrawingTools.Polygon && _currentDrawingShape is PolygonShape polygonPreview)
            {
                // Always maintain one preview point at the end
                // If we have N clicked points, we should have N+1 points total (last one is preview)
                var expectedPointCount = _polygonPoints.Count + 1;
                
                // Adjust points list to expected count
                while (polygonPreview.Points.Count < expectedPointCount)
                {
                    polygonPreview.Points.Add(point);
                }
                while (polygonPreview.Points.Count > expectedPointCount)
                {
                    polygonPreview.Points.RemoveAt(polygonPreview.Points.Count - 1);
                }
                
                // Update the last point (preview point) to current mouse position
                if (polygonPreview.Points.Count > 0)
                {
                    polygonPreview.Points[polygonPreview.Points.Count - 1] = point;
                }
                return;
            }

            // Handle drag-based shapes
            switch (_currentDrawingShape)
            {
                case LineShape line:
                    line.EndPoint = point;
                    break;

                case RectangleShape rect:
                    rect.Width = Math.Abs(point.X - _startPoint.X);
                    rect.Height = Math.Abs(point.Y - _startPoint.Y);
                    rect.TopLeft = new Point(
                        Math.Min(_startPoint.X, point.X),
                        Math.Min(_startPoint.Y, point.Y)
                    );
                    break;

                case CircleShape circle:
                    var radius = Math.Sqrt(Math.Pow(point.X - _startPoint.X, 2) + Math.Pow(point.Y - _startPoint.Y, 2));
                    circle.Radius = radius;
                    break;

                case OvalShape oval:
                    oval.RadiusX = Math.Abs(point.X - _startPoint.X);
                    oval.RadiusY = Math.Abs(point.Y - _startPoint.Y);
                    break;
            }
        }

        /// <summary>
        /// End drawing
        /// </summary>
        public async Task EndDrawingAsync()
        {
            if (_currentDrawingShape == null || CurrentCanvas == null) return;

            try
            {
                // For Triangle - need 3 clicks
                if (CurrentTool == Helpers.Constants.DrawingTools.Triangle)
                {
                    if (_polygonPoints.Count < 3)
                    {
                        return; // Need more clicks
                    }
                    
                    // Save and reset
                    await _drawingService.SaveShapeAsync(CurrentCanvas.Id, _currentDrawingShape);
                    _currentDrawingShape = null;
                    _polygonPoints.Clear();
                    return;
                }

                // For Polygon - need at least 3 points, double-click or right-click to finish
                if (CurrentTool == Helpers.Constants.DrawingTools.Polygon)
                {
                    // Don't save yet - wait for finish signal
                    return;
                }

                // For drag-based shapes - validate before saving
                bool isValidShape = _currentDrawingShape switch
                {
                    LineShape line => Math.Abs(line.StartPoint.X - line.EndPoint.X) > 1 || Math.Abs(line.StartPoint.Y - line.EndPoint.Y) > 1,
                    RectangleShape rect => rect.Width > 5 && rect.Height > 5,
                    CircleShape circle => circle.Radius > 5,
                    OvalShape oval => oval.RadiusX > 5 && oval.RadiusY > 5,
                    _ => false
                };

                if (isValidShape)
                {
                    // Save only if shape has valid dimensions
                    await _drawingService.SaveShapeAsync(CurrentCanvas.Id, _currentDrawingShape);
                }
                else
                {
                    // Remove invalid shape from collection
                    Shapes.Remove(_currentDrawingShape);
                    System.Diagnostics.Debug.WriteLine($"Shape too small, not saved: {_currentDrawingShape.GetType().Name}");
                }
                
                _currentDrawingShape = null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error ending drawing: {ex.Message}");
            }
        }

        /// <summary>
        /// Finish polygon drawing (double-click or right-click)
        /// </summary>
        public async Task FinishPolygonAsync()
        {
            if (CurrentTool == Helpers.Constants.DrawingTools.Polygon && 
                _currentDrawingShape is PolygonShape polygon && 
                _polygonPoints.Count >= 3)
            {
                try
                {
                    // Remove preview point
                    if (polygon.Points.Count > _polygonPoints.Count)
                    {
                        polygon.Points.RemoveAt(polygon.Points.Count - 1);
                    }

                    // Save
                    await _drawingService.SaveShapeAsync(CurrentCanvas!.Id, _currentDrawingShape);
                    _currentDrawingShape = null;
                    _polygonPoints.Clear();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error finishing polygon: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Delete selected shape
        /// </summary>
        [RelayCommand(CanExecute = nameof(CanDeleteShape))]
        private async Task DeleteShapeAsync()
        {
            if (SelectedShape == null) return;

            try
            {
                var success = await _drawingService.DeleteShapeAsync(SelectedShape.Id);
                if (success)
                {
                    Shapes.Remove(SelectedShape);
                    SelectedShape = null;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error deleting shape: {ex.Message}");
            }
        }

        private bool CanDeleteShape() => SelectedShape != null;

        /// <summary>
        /// Update selected shape in database
        /// </summary>
        public async Task UpdateSelectedShapeAsync()
        {
            if (SelectedShape == null) return;

            try
            {
                await _drawingService.UpdateShapeAsync(SelectedShape);
                System.Diagnostics.Debug.WriteLine($"Shape {SelectedShape.Id} updated in database");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating shape: {ex.Message}");
            }
        }

        /// <summary>
        /// Clear canvas
        /// </summary>
        [RelayCommand]
        private void ClearCanvas()
        {
            Shapes.Clear();
            SelectedShape = null;
        }

        /// <summary>
        /// Save canvas
        /// </summary>
        [RelayCommand]
        private async Task SaveCanvasAsync()
        {
            if (CurrentCanvas == null) return;

            try
            {
                IsBusy = true;
                ShowSaveMessage = false;

                // Update canvas name and metadata
                CurrentCanvas.UpdatedAt = DateTime.Now;
                var success = await _drawingService.UpdateCanvasAsync(CurrentCanvas);
                
                if (success)
                {
                    SaveMessage = $"? Canvas '{CurrentCanvas.Name}' saved successfully at {DateTime.Now:HH:mm:ss}";
                    System.Diagnostics.Debug.WriteLine("Canvas saved successfully");
                }
                else
                {
                    SaveMessage = "? Failed to save canvas. Please try again.";
                    System.Diagnostics.Debug.WriteLine("Failed to save canvas");
                }

                ShowSaveMessage = true;

                // Auto-hide message after 3 seconds
                await Task.Delay(3000);
                ShowSaveMessage = false;
            }
            catch (Exception ex)
            {
                SaveMessage = $"? Error: {ex.Message}";
                ShowSaveMessage = true;
                System.Diagnostics.Debug.WriteLine($"Error saving canvas: {ex.Message}");
                
                await Task.Delay(3000);
                ShowSaveMessage = false;
            }
            finally
            {
                IsBusy = false;
            }
        }

        public override void OnNavigatedTo(object? parameter = null)
        {
            base.OnNavigatedTo(parameter);
            
            // Check if parameter is canvas ID or Canvas object
            if (parameter is int canvasId && canvasId > 0)
            {
                System.Diagnostics.Debug.WriteLine($">>> Navigated with canvas ID: {canvasId}");
                _ = LoadCanvasAsync(canvasId);
            }
            else if (parameter is Canvas canvas)
            {
                System.Diagnostics.Debug.WriteLine($">>> Navigated with canvas object: {canvas.Name}");
                _ = LoadCanvasAsync(canvas);
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($">>> Navigated without canvas, showing picker");
                ShowCanvasPicker = true;
            }
        }
    }
}
