using BTCN.Services.Statistics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace BTCN.ViewModels
{
    /// <summary>
    /// ViewModel for Dashboard page with charts and statistics
    /// </summary>
    public partial class DashboardViewModel : BaseViewModel
    {
        private readonly IStatisticsService _statisticsService;
        private readonly Services.Profile.IProfileService _profileService;

        [ObservableProperty]
        private int _totalCanvases;

        [ObservableProperty]
        private int _totalShapes;

        [ObservableProperty]
        private int _totalTemplates;

        [ObservableProperty]
        private ObservableCollection<ShapeStatistics> _shapeTypeStatistics = new();

        [ObservableProperty]
        private ObservableCollection<TemplateStatistics> _popularTemplates = new();

        public DashboardViewModel(IStatisticsService statisticsService, Services.Profile.IProfileService profileService)
        {
            _statisticsService = statisticsService;
            _profileService = profileService;
            Title = "Dashboard";
        }

        [RelayCommand]
        private async Task LoadStatisticsAsync()
        {
            try
            {
                IsBusy = true;

                var activeProfile = await _profileService.GetActiveProfileAsync();
                if (activeProfile == null)
                {
                    return;
                }

                TotalCanvases = await _statisticsService.GetTotalCanvasCountAsync(activeProfile.Id);
                TotalShapes = await _statisticsService.GetTotalShapeCountAsync(activeProfile.Id);
                TotalTemplates = await _statisticsService.GetTotalTemplateCountAsync(activeProfile.Id);

                var shapeStats = await _statisticsService.GetShapeTypeStatisticsAsync(activeProfile.Id);
                ShapeTypeStatistics.Clear();
                foreach (var stat in shapeStats)
                {
                    ShapeTypeStatistics.Add(stat);
                }

                var templateStats = await _statisticsService.GetPopularTemplatesStatisticsAsync(activeProfile.Id, 5);
                PopularTemplates.Clear();
                foreach (var stat in templateStats)
                {
                    PopularTemplates.Add(stat);
                }
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading statistics: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task RefreshAsync()
        {
            await LoadStatisticsAsync();
        }
    }
}
