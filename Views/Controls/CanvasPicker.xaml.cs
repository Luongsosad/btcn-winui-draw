using BTCN.Models;
using BTCN.Services.Drawing;
using BTCN.Services.Profile;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using CanvasModel = BTCN.Models.Canvas;

namespace BTCN.Views.Controls
{
    public sealed partial class CanvasPicker : UserControl
    {
        private readonly IDrawingService _drawingService;
        private readonly IProfileService _profileService;

        public ObservableCollection<CanvasModel> Canvases { get; } = new();
        public bool HasCanvases => Canvases.Count > 0;

        public event EventHandler<CanvasModel>? CanvasSelected;
        public event EventHandler<CanvasModel>? NewCanvasRequested;

        public CanvasPicker()
        {
            InitializeComponent();
            _drawingService = App.GetService<IDrawingService>();
            _profileService = App.GetService<IProfileService>();

            Loaded += CanvasPicker_Loaded;
        }

        private async void CanvasPicker_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadCanvasesAsync();
        }

        private async System.Threading.Tasks.Task LoadCanvasesAsync()
        {
            try
            {
                var activeProfile = await _profileService.GetActiveProfileAsync();
                if (activeProfile == null) return;

                var canvases = await _drawingService.GetCanvasesForProfileAsync(activeProfile.Id);
                
                Canvases.Clear();
                foreach (var canvas in canvases)
                {
                    // Get shape count
                    var shapes = await _drawingService.GetShapesForCanvasAsync(canvas.Id);
                    canvas.ShapeCount = shapes.Count;
                    Canvases.Add(canvas);
                }

                // Notify property changed
                Bindings.Update();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading canvases: {ex.Message}");
            }
        }

        private async void CreateNewCanvas_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var activeProfile = await _profileService.GetActiveProfileAsync();
                if (activeProfile == null) return;

                var newCanvas = new CanvasModel
                {
                    Name = $"Canvas {DateTime.Now:yyyy-MM-dd HH:mm}",
                    Width = activeProfile.DefaultCanvasWidth,
                    Height = activeProfile.DefaultCanvasHeight,
                    BackgroundColor = activeProfile.DefaultCanvasBackground,
                    ProfileId = activeProfile.Id
                };

                var created = await _drawingService.CreateCanvasAsync(newCanvas);
                if (created != null)
                {
                    NewCanvasRequested?.Invoke(this, created);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error creating canvas: {ex.Message}");
            }
        }

        private void OpenCanvas_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is CanvasModel canvas)
            {
                CanvasSelected?.Invoke(this, canvas);
            }
        }

        private async void DeleteCanvas_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is CanvasModel canvas)
            {
                var dialog = new ContentDialog
                {
                    Title = "Delete Canvas",
                    Content = $"Are you sure you want to delete '{canvas.Name}'? This action cannot be undone.",
                    PrimaryButtonText = "Delete",
                    CloseButtonText = "Cancel",
                    DefaultButton = ContentDialogButton.Close,
                    XamlRoot = XamlRoot
                };

                var result = await dialog.ShowAsync();
                if (result == ContentDialogResult.Primary)
                {
                    var success = await _drawingService.DeleteCanvasAsync(canvas.Id);
                    if (success)
                    {
                        Canvases.Remove(canvas);
                        Bindings.Update();
                    }
                }
            }
        }
    }
}
