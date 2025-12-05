using BTCN.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;

namespace BTCN.Views
{
    public sealed partial class ProfileSelectorDialog : ContentDialog
    {
        public ProfileListViewModel ViewModel { get; }

        public ProfileSelectorDialog()
        {
            InitializeComponent();
            ViewModel = App.GetService<ProfileListViewModel>();
            DataContext = ViewModel;

            // Load profiles when dialog opens
            Loaded += ProfileSelectorDialog_Loaded;
        }

        private async void ProfileSelectorDialog_Loaded(object sender, RoutedEventArgs e)
        {
            await ViewModel.LoadProfilesCommand.ExecuteAsync(null);
        }

        private async void ContentDialog_PrimaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
        {
            if (ViewModel.SelectedProfile != null)
            {
                await ViewModel.SetActiveProfileCommand.ExecuteAsync(ViewModel.SelectedProfile);
            }
        }

        private async void ContentDialog_SecondaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
        {
            // Don't close this dialog yet, but defer the action
            args.Cancel = true;

            // Close this dialog first
            this.Hide();

            // Small delay to ensure first dialog is fully closed
            await System.Threading.Tasks.Task.Delay(100);

            try
            {
                var newProfile = ViewModel.CreateNewProfile();
                var editorDialog = new ProfileEditorDialog(newProfile)
                {
                    XamlRoot = this.XamlRoot
                };

                var result = await editorDialog.ShowAsync();
                if (result == ContentDialogResult.Primary)
                {
                    await ViewModel.LoadProfilesCommand.ExecuteAsync(null);
                }
            }
            finally
            {
                // Show this dialog again after editor is closed
                _ = this.ShowAsync();
            }
        }

        private async void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is ProfileViewModel profile)
            {
                // Close this dialog first
                this.Hide();

                // Small delay to ensure dialog is fully closed
                await System.Threading.Tasks.Task.Delay(100);

                try
                {
                    var editorDialog = new ProfileEditorDialog(profile)
                    {
                        XamlRoot = this.XamlRoot
                    };

                    var result = await editorDialog.ShowAsync();
                    if (result == ContentDialogResult.Primary)
                    {
                        await ViewModel.LoadProfilesCommand.ExecuteAsync(null);
                    }
                }
                finally
                {
                    // Show this dialog again after editor is closed
                    _ = this.ShowAsync();
                }
            }
        }

        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is ProfileViewModel profile)
            {
                // Close this dialog first
                this.Hide();

                // Small delay to ensure dialog is fully closed
                await System.Threading.Tasks.Task.Delay(100);

                try
                {
                    var confirmDialog = new ContentDialog
                    {
                        Title = "Confirm Delete",
                        Content = $"Are you sure you want to delete profile '{profile.Name}'?",
                        PrimaryButtonText = "Delete",
                        CloseButtonText = "Cancel",
                        DefaultButton = ContentDialogButton.Close,
                        XamlRoot = this.XamlRoot
                    };

                    var result = await confirmDialog.ShowAsync();
                    if (result == ContentDialogResult.Primary)
                    {
                        await ViewModel.DeleteProfileCommand.ExecuteAsync(profile);
                    }
                }
                finally
                {
                    // Show this dialog again after confirmation is closed
                    _ = this.ShowAsync();
                }
            }
        }
    }
}
