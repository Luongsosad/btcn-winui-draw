using BTCN.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;

namespace BTCN.Views
{
    public sealed partial class HomePage : Page
    {
        public HomeViewModel ViewModel { get; }

        public HomePage()
        {
            InitializeComponent();
            ViewModel = App.GetService<HomeViewModel>();
            DataContext = ViewModel;
        }

        private async void ShowProfileSelector(object sender, RoutedEventArgs e)
        {
            var dialog = new ProfileSelectorDialog
            {
                XamlRoot = this.XamlRoot
            };

            var result = await dialog.ShowAsync();
            
            if (result == ContentDialogResult.Primary)
            {
                // Reload active profile
                await ViewModel.LoadActiveProfileCommand.ExecuteAsync(null);
            }
        }
    }
}
