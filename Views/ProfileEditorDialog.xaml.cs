using BTCN.Services.Profile;
using BTCN.ViewModels;
using Microsoft.UI.Xaml.Controls;
using System;

namespace BTCN.Views
{
    public sealed partial class ProfileEditorDialog : ContentDialog
    {
        public ProfileViewModel ViewModel { get; }
        private readonly IProfileService _profileService;

        public ProfileEditorDialog(ProfileViewModel viewModel)
        {
            InitializeComponent();
            ViewModel = viewModel;
            DataContext = ViewModel;
            
            // Get singleton ProfileService
            _profileService = App.GetService<IProfileService>();
        }

        private async void ContentDialog_PrimaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
        {
            // Validate before closing
            var deferral = args.GetDeferral();
            
            try
            {
                System.Diagnostics.Debug.WriteLine("=== Save Profile Started ===");
                System.Diagnostics.Debug.WriteLine("Validating profile...");
                
                var isValid = await ViewModel.ValidateAsync(_profileService);
                
                if (!isValid)
                {
                    System.Diagnostics.Debug.WriteLine($"Validation failed: {ViewModel.ValidationError}");
                    args.Cancel = true;
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("Validation passed, saving...");
                    var success = await ViewModel.SaveAsync(_profileService);
                    
                    if (!success)
                    {
                        System.Diagnostics.Debug.WriteLine($"Save failed: {ViewModel.ValidationError}");
                        args.Cancel = true;
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("Profile saved successfully");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"=== Save Profile ERROR ===");
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
                
                // Show error to user
                if (ex.InnerException != null)
                {
                    ViewModel.ValidationError = $"Database Error: {ex.InnerException.Message}";
                }
                else
                {
                    ViewModel.ValidationError = $"Error: {ex.Message}";
                }
                
                args.Cancel = true;
            }
            finally
            {
                deferral.Complete();
            }
        }
    }
}
