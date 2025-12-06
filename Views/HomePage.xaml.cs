using BTCN.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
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

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            ViewModel.OnNavigatedTo(e.Parameter);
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

        private async void DeactivateProfile(object sender, RoutedEventArgs e)
        {
            await ViewModel.DeactivateProfileCommand.ExecuteAsync(null);
        }
    }
}
