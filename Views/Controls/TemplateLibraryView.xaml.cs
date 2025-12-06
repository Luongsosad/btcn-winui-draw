using BTCN.ViewModels;
using Microsoft.UI.Xaml.Controls;

namespace BTCN.Views.Controls
{
    public sealed partial class TemplateLibraryView : UserControl
    {
        public TemplateLibraryViewModel ViewModel { get; }

        public TemplateLibraryView()
        {
            InitializeComponent();
            ViewModel = App.GetService<TemplateLibraryViewModel>();
            DataContext = ViewModel;
            
            // Auto-load data when control becomes visible
            Loaded += TemplateLibraryView_Loaded;
        }

        private async void TemplateLibraryView_Loaded(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            // Load templates when view becomes visible
            await ViewModel.LoadTemplatesCommand.ExecuteAsync(null);
        }
    }
}
