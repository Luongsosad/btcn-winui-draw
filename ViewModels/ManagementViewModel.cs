using BTCN.Services.Navigation;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace BTCN.ViewModels
{
    /// <summary>
    /// Main ViewModel for Management Page
    /// </summary>
    public partial class ManagementViewModel : BaseViewModel
    {
        private readonly NavigationService _navigationService;
        
        [ObservableProperty]
        private string _currentSection = "Dashboard";

        [ObservableProperty]
        private ObservableCollection<string> _breadcrumbs = new();

        public DashboardViewModel DashboardVM { get; }
        public CanvasListViewModel CanvasListVM { get; }
        public TemplateLibraryViewModel TemplateLibraryVM { get; }

        public ManagementViewModel(
            DashboardViewModel dashboardVM,
            CanvasListViewModel canvasListVM,
            TemplateLibraryViewModel templateLibraryVM,
            NavigationService navigationService)
        {
            DashboardVM = dashboardVM;
            CanvasListVM = canvasListVM;
            TemplateLibraryVM = templateLibraryVM;
            _navigationService = navigationService;
            
            Title = "Management";
            
            UpdateBreadcrumbs();
        }

        [RelayCommand]
        private void NavigateToSection(string section)
        {
            CurrentSection = section;
            UpdateBreadcrumbs();
        }

        private void UpdateBreadcrumbs()
        {
            Breadcrumbs.Clear();
            Breadcrumbs.Add("Management");
            Breadcrumbs.Add(CurrentSection);
        }

        [RelayCommand]
        private void GoBack()
        {
            _navigationService.GoBack();
        }
    }
}
