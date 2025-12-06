using BTCN.Services.Statistics;
using BTCN.ViewModels;
using Microsoft.UI.Xaml.Controls;

namespace BTCN.Views.Controls
{
    public sealed partial class DashboardView : UserControl
    {
        public DashboardViewModel ViewModel { get; }

        public DashboardView()
        {
            InitializeComponent();
            ViewModel = App.GetService<DashboardViewModel>();
            DataContext = ViewModel;
            
            // Auto-load data when control becomes visible
            Loaded += DashboardView_Loaded;
        }

        private async void DashboardView_Loaded(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            // Load statistics when view becomes visible
            await ViewModel.LoadStatisticsCommand.ExecuteAsync(null);
        }
    }
}
