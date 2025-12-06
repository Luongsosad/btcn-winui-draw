using BTCN.Services.Drawing;
using BTCN.Services.Profile;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace BTCN.ViewModels
{
    /// <summary>
    /// ViewModel for Canvas List management
    /// </summary>
    public partial class CanvasListViewModel : BaseViewModel
    {
        private readonly IDrawingService _drawingService;
        private readonly IProfileService _profileService;

        [ObservableProperty]
        private ObservableCollection<CanvasViewModel> _canvases = new();

        [ObservableProperty]
        private CanvasViewModel? _selectedCanvas;

        [ObservableProperty]
        private bool _hasCanvases;

        public CanvasListViewModel(IDrawingService drawingService, IProfileService profileService)
        {
            _drawingService = drawingService;
            _profileService = profileService;
            Title = "Canvas Management";
        }

        [RelayCommand]
        private async Task LoadCanvasesAsync()
        {
            try
            {
                IsBusy = true;

                var activeProfile = await _profileService.GetActiveProfileAsync();
                if (activeProfile == null)
                {
                    Canvases.Clear();
                    HasCanvases = false;
                    return;
                }

                var canvasList = await _drawingService.GetCanvasesForProfileAsync(activeProfile.Id);
                
                Canvases.Clear();
                foreach (var canvas in canvasList)
                {
                    var vm = new CanvasViewModel();
                    vm.LoadFromModel(canvas);
                    Canvases.Add(vm);
                }

                HasCanvases = Canvases.Any();
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading canvases: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task DeleteCanvasAsync(CanvasViewModel? canvas)
        {
            if (canvas == null) return;

            try
            {
                var success = await _drawingService.DeleteCanvasAsync(canvas.Id);
                if (success)
                {
                    Canvases.Remove(canvas);
                    HasCanvases = Canvases.Any();
                }
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error deleting canvas: {ex.Message}");
            }
        }

        [RelayCommand]
        private void OpenCanvas(CanvasViewModel? canvas)
        {
            if (canvas == null) return;

            var navigationService = App.GetService<Services.Navigation.NavigationService>();
            navigationService.NavigateTo(typeof(Views.DrawingPage), canvas.Id);
        }
    }
}
