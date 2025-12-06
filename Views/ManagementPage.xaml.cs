using BTCN.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace BTCN.Views
{
    public sealed partial class ManagementPage : Page
    {
        public ManagementViewModel ViewModel { get; }

        public ManagementPage()
        {
            InitializeComponent();
            ViewModel = App.GetService<ManagementViewModel>();
            DataContext = ViewModel;
            
            ViewModel.PropertyChanged += ViewModel_PropertyChanged;
            
            // Ensure views are loaded when page is first created
            Loaded += ManagementPage_Loaded;
        }

        private void ManagementPage_Loaded(object sender, RoutedEventArgs e)
        {
            // Views will auto-load their data when their Loaded event fires
            // This happens because they are in the visual tree
        }

        private void ViewModel_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ViewModel.CurrentSection))
            {
                UpdateSectionVisibility();
            }
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            UpdateSectionVisibility();
        }

        private void UpdateSectionVisibility()
        {
            DashboardView.Visibility = ViewModel.CurrentSection == "Dashboard" ? Visibility.Visible : Visibility.Collapsed;
            CanvasListView.Visibility = ViewModel.CurrentSection == "Canvases" ? Visibility.Visible : Visibility.Collapsed;
            TemplateLibraryView.Visibility = ViewModel.CurrentSection == "Templates" ? Visibility.Visible : Visibility.Collapsed;
        }
    }
}
