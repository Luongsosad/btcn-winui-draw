using BTCN.Models;
using BTCN.Services.Profile;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Threading.Tasks;

namespace BTCN.ViewModels
{
    /// <summary>
    /// ViewModel for a single Profile
    /// </summary>
    public partial class ProfileViewModel : BaseViewModel
    {
        [ObservableProperty]
        private int _id;

        [ObservableProperty]
        private string _name = string.Empty;

        [ObservableProperty]
        private string _theme = Helpers.Constants.Themes.System;

        [ObservableProperty]
        private int _defaultCanvasWidth = 1000;

        [ObservableProperty]
        private int _defaultCanvasHeight = 800;

        [ObservableProperty]
        private string _defaultCanvasBackground = "#FFFFFF";

        [ObservableProperty]
        private string _defaultStrokeColor = "#000000";

        [ObservableProperty]
        private double _defaultStrokeThickness = 2.0;

        [ObservableProperty]
        private string _defaultStrokeStyle = Helpers.Constants.StrokeStyles.Solid;

        [ObservableProperty]
        private bool _isActive;

        [ObservableProperty]
        private DateTime _createdAt;

        [ObservableProperty]
        private DateTime _updatedAt;

        [ObservableProperty]
        private string _validationError = string.Empty;

        public ProfileViewModel()
        {
        }

        /// <summary>
        /// Load profile from model
        /// </summary>
        public void LoadFromModel(Profile profile)
        {
            Id = profile.Id;
            Name = profile.Name;
            Theme = profile.Theme;
            DefaultCanvasWidth = profile.DefaultCanvasWidth;
            DefaultCanvasHeight = profile.DefaultCanvasHeight;
            DefaultCanvasBackground = profile.DefaultCanvasBackground;
            DefaultStrokeColor = profile.DefaultStrokeColor;
            DefaultStrokeThickness = profile.DefaultStrokeThickness;
            DefaultStrokeStyle = profile.DefaultStrokeStyle;
            IsActive = profile.IsActive;
            CreatedAt = profile.CreatedAt;
            UpdatedAt = profile.UpdatedAt;
        }

        /// <summary>
        /// Convert to model
        /// </summary>
        public Profile ToModel()
        {
            return new Profile
            {
                Id = Id,
                Name = Name,
                Theme = Theme,
                DefaultCanvasWidth = DefaultCanvasWidth,
                DefaultCanvasHeight = DefaultCanvasHeight,
                DefaultCanvasBackground = DefaultCanvasBackground,
                DefaultStrokeColor = DefaultStrokeColor,
                DefaultStrokeThickness = DefaultStrokeThickness,
                DefaultStrokeStyle = DefaultStrokeStyle,
                IsActive = IsActive,
                CreatedAt = CreatedAt,
                UpdatedAt = UpdatedAt
            };
        }

        /// <summary>
        /// Validate the profile
        /// </summary>
        public async Task<bool> ValidateAsync(IProfileService profileService)
        {
            ValidationError = string.Empty;

            if (string.IsNullOrWhiteSpace(Name))
            {
                ValidationError = "Profile name is required";
                return false;
            }

            if (DefaultCanvasWidth <= 0 || DefaultCanvasHeight <= 0)
            {
                ValidationError = "Canvas dimensions must be positive";
                return false;
            }

            if (DefaultStrokeThickness <= 0)
            {
                ValidationError = "Stroke thickness must be positive";
                return false;
            }

            var isValid = await profileService.ValidateProfileAsync(ToModel());
            if (!isValid)
            {
                ValidationError = "Profile name already exists or invalid data";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Save the profile
        /// </summary>
        public async Task<bool> SaveAsync(IProfileService profileService)
        {
            if (!await ValidateAsync(profileService))
            {
                return false;
            }

            try
            {
                IsBusy = true;
                var profile = ToModel();

                if (Id == 0)
                {
                    var created = await profileService.CreateProfileAsync(profile);
                    Id = created.Id; // Update ID after creation
                }
                else
                {
                    await profileService.UpdateProfileAsync(profile);
                }

                return true;
            }
            catch (Exception ex)
            {
                ValidationError = $"Error saving profile: {ex.Message}";
                System.Diagnostics.Debug.WriteLine($"Save profile error: {ex}");
                return false;
            }
            finally
            {
                IsBusy = false;
            }
        }

        /// <summary>
        /// Set as active profile
        /// </summary>
        public async Task<bool> SetActiveAsync(IProfileService profileService)
        {
            try
            {
                IsBusy = true;
                var success = await profileService.SetActiveProfileAsync(Id);
                if (success)
                {
                    IsActive = true;
                }
                return success;
            }
            catch (Exception ex)
            {
                ValidationError = $"Error setting active profile: {ex.Message}";
                System.Diagnostics.Debug.WriteLine($"Set active profile error: {ex}");
                return false;
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
