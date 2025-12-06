using BTCN.ViewModels;
using Microsoft.UI.Xaml.Controls;

namespace BTCN.Views.Controls
{
    public sealed partial class CanvasListView : UserControl
    {
        public CanvasListViewModel ViewModel { get; }

        public CanvasListView()
        {
            InitializeComponent();
            ViewModel = App.GetService<CanvasListViewModel>();
            DataContext = ViewModel;
            
            // Auto-load data when control becomes visible
            Loaded += CanvasListView_Loaded;
        }

        private async void CanvasListView_Loaded(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            // Load canvases when view becomes visible
            await ViewModel.LoadCanvasesCommand.ExecuteAsync(null);
        }

        private void OpenCanvas_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is CanvasViewModel canvas)
            {
                ViewModel.OpenCanvasCommand.Execute(canvas);
            }
        }
    }
}
