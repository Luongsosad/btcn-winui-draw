using BTCN.Services.Profile;
using BTCN.ViewModels;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Threading.Tasks;

namespace BTCN.ViewModels
{
    /// <summary>
    /// ViewModel for Home Page
    /// </summary>
    public partial class HomeViewModel : BaseViewModel
    {
        private readonly ProfileListViewModel _profileListViewModel;
        private readonly IProfileService _profileService;

        [ObservableProperty]
        private ProfileViewModel? _activeProfile;

        [ObservableProperty]
        private bool _hasActiveProfile;

        [ObservableProperty]
        private string _welcomeMessage = "Welcome to BTCN Drawing App";

        public ProfileListViewModel ProfileList => _profileListViewModel;

        public HomeViewModel(ProfileListViewModel profileListViewModel, IProfileService profileService)
        {
            _profileListViewModel = profileListViewModel;
            _profileService = profileService;
            Title = "Home";
            
            System.Diagnostics.Debug.WriteLine(">>> HomeViewModel: Initialized");
        }

        /// <summary>
        /// Load active profile
        /// </summary>
        [RelayCommand]
        private async Task LoadActiveProfileAsync()
        {
            try
            {
                IsBusy = true;
                
                var profile = await _profileService.GetActiveProfileAsync();
                if (profile != null)
                {
                    var vm = new ProfileViewModel();
                    vm.LoadFromModel(profile);
                    ActiveProfile = vm;
                    HasActiveProfile = true;
                    WelcomeMessage = $"Welcome back, {profile.Name}.";
                }
                else
                {
                    ActiveProfile = null;
                    HasActiveProfile = false;
                    WelcomeMessage = "Please select or create a profile to start";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading active profile: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        /// <summary>
        /// Navigate to Drawing page
        /// </summary>
        [RelayCommand(CanExecute = nameof(HasActiveProfile))]
        private void StartDrawing()
        {
            // Will be implemented with navigation
        }

        /// <summary>
        /// Navigate to Management page
        /// </summary>
        [RelayCommand(CanExecute = nameof(HasActiveProfile))]
        private void OpenManagement()
        {
            // Will be implemented with navigation
        }

        public override void OnNavigatedTo(object? parameter = null)
        {
            base.OnNavigatedTo(parameter);
            _ = LoadActiveProfileAsync();
        }
    }
}
