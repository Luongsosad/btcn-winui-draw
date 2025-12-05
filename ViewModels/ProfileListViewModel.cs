using BTCN.Models;
using BTCN.Services.Profile;
using BTCN.Services.Theme;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace BTCN.ViewModels
{
    /// <summary>
    /// ViewModel for managing list of Profiles
    /// </summary>
    public partial class ProfileListViewModel : BaseViewModel
    {
        private readonly IProfileService _profileService;
        private readonly ThemeService _themeService;

        [ObservableProperty]
        private ObservableCollection<ProfileViewModel> _profiles = new();

        [ObservableProperty]
        private ProfileViewModel? _selectedProfile;

        [ObservableProperty]
        private ProfileViewModel? _activeProfile;

        [ObservableProperty]
        private bool _hasProfiles;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        public ProfileListViewModel(IProfileService profileService, ThemeService themeService)
        {
            _profileService = profileService;
            _themeService = themeService;
            Title = "Profile Management";
        }

        /// <summary>
        /// Load all profiles
        /// </summary>
        [RelayCommand]
        private async Task LoadProfilesAsync()
        {
            try
            {
                IsBusy = true;
                ErrorMessage = string.Empty;

                var profiles = await _profileService.GetAllProfilesAsync();
                
                Profiles.Clear();
                foreach (var profile in profiles)
                {
                    var vm = new ProfileViewModel();
                    vm.LoadFromModel(profile);
                    Profiles.Add(vm);

                    if (profile.IsActive)
                    {
                        ActiveProfile = vm;
                    }
                }

                HasProfiles = Profiles.Any();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error loading profiles: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        /// <summary>
        /// Create a new profile
        /// </summary>
        public ProfileViewModel CreateNewProfile()
        {
            var vm = new ProfileViewModel
            {
                Name = "New Profile",
                Theme = Helpers.Constants.Themes.System,
                DefaultCanvasWidth = 1000,
                DefaultCanvasHeight = 800,
                DefaultCanvasBackground = "#FFFFFF",
                DefaultStrokeColor = "#000000",
                DefaultStrokeThickness = 2.0,
                DefaultStrokeStyle = Helpers.Constants.StrokeStyles.Solid
            };

            return vm;
        }

        /// <summary>
        /// Delete a profile
        /// </summary>
        [RelayCommand]
        private async Task DeleteProfileAsync(ProfileViewModel profile)
        {
            try
            {
                IsBusy = true;
                ErrorMessage = string.Empty;

                var success = await _profileService.DeleteProfileAsync(profile.Id);
                if (success)
                {
                    Profiles.Remove(profile);
                    HasProfiles = Profiles.Any();

                    // Reload to get new active profile if needed
                    await LoadProfilesAsync();
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error deleting profile: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        /// <summary>
        /// Set profile as active
        /// </summary>
        [RelayCommand]
        private async Task SetActiveProfileAsync(ProfileViewModel profile)
        {
            try
            {
                IsBusy = true;
                ErrorMessage = string.Empty;

                var success = await _profileService.SetActiveProfileAsync(profile.Id);
                if (success)
                {
                    // Update all profiles
                    foreach (var p in Profiles)
                    {
                        p.IsActive = (p.Id == profile.Id);
                    }

                    ActiveProfile = profile;

                    // Apply theme from profile
                    await _themeService.SetThemeAsync(profile.Theme);
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error setting active profile: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        /// <summary>
        /// Get the active profile
        /// </summary>
        public async Task<Profile?> GetActiveProfileAsync()
        {
            return await _profileService.GetActiveProfileAsync();
        }

        /// <summary>
        /// Called when navigated to
        /// </summary>
        public override void OnNavigatedTo(object? parameter = null)
        {
            base.OnNavigatedTo(parameter);
            _ = LoadProfilesAsync();
        }
    }
}
