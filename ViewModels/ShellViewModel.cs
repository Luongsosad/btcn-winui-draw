using BTCN.Services.Navigation;
using BTCN.Services.Profile;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace BTCN.ViewModels
{
    /// <summary>
    /// ViewModel for the Shell page
    /// </summary>
    public partial class ShellViewModel : BaseViewModel
    {
        private readonly NavigationService _navigationService;
        private readonly IProfileService _profileService;

        [ObservableProperty]
        private bool _canGoBack;

        [ObservableProperty]
        private ObservableCollection<string> _breadcrumbs = new();

        public ShellViewModel(NavigationService navigationService, IProfileService profileService)
        {
            _navigationService = navigationService;
            _profileService = profileService;
            _navigationService.NavigationChanged += OnNavigationChanged;
            _navigationService.PageNavigated += OnPageNavigated;
            Title = "BTCN - Drawing App";
        }

        [ObservableProperty]
        private string _selectedNavigationTag = "Home";

        public event EventHandler<string>? NavigationTagChanged;

        public void InitializeNavigation(Frame frame)
        {
            _navigationService.Frame = frame;
            
            // Register pages
            _navigationService.RegisterPage("Home", typeof(Views.HomePage));
            _navigationService.RegisterPage("Drawing", typeof(Views.DrawingPage));
            _navigationService.RegisterPage("Management", typeof(Views.ManagementPage));
            _navigationService.RegisterPage("Settings", typeof(Views.SettingsPage));

            // Navigate to home by default
            NavigateTo("Home");
        }

        public void NavigateTo(string pageKey)
        {
            _navigationService.NavigateTo(pageKey);
            // Don't update breadcrumbs here - let OnPageNavigated handle it after successful navigation
        }

        /// <summary>
        /// Check if navigation to a page requires an active profile
        /// </summary>
        /// <param name="pageKey">The page key to check</param>
        /// <returns>True if the page requires an active profile, false otherwise</returns>
        private bool RequiresActiveProfile(string pageKey)
        {
            return pageKey == "Drawing" || pageKey == "Management";
        }

        /// <summary>
        /// Check if there is an active profile
        /// </summary>
        /// <returns>Task that returns true if there is an active profile</returns>
        public async Task<bool> HasActiveProfileAsync()
        {
            try
            {
                var profile = await _profileService.GetActiveProfileAsync();
                return profile != null;
            }
            catch
            {
                return false;
            }
        }

        public event EventHandler<string>? NavigationBlocked;

        /// <summary>
        /// Navigate to a page with profile check
        /// </summary>
        public async Task<bool> NavigateToAsync(string pageKey)
        {
            // Check if the page requires an active profile
            if (RequiresActiveProfile(pageKey))
            {
                var hasProfile = await HasActiveProfileAsync();
                if (!hasProfile)
                {
                    // Notify that navigation is blocked
                    NavigationBlocked?.Invoke(this, pageKey);
                    return false;
                }
            }

            // Proceed with navigation
            NavigateTo(pageKey);
            return true;
        }

        public void NavigateToSettings()
        {
            NavigateTo("Settings");
        }

        public void NavigateToBreadcrumb(string page)
        {
            NavigateTo(page);
        }

        [RelayCommand]
        public void GoBack()
        {
            if (_navigationService.CanGoBack)
            {
                _navigationService.GoBack();
            }
        }

        private void OnNavigationChanged(object? sender, bool canGoBack)
        {
            CanGoBack = canGoBack;
        }

        private void OnPageNavigated(object? sender, Type pageType)
        {
            // Update selected navigation tag based on page type
            var tag = pageType.Name switch
            {
                "HomePage" => "Home",
                "DrawingPage" => "Drawing",
                "ManagementPage" => "Management",
                "SettingsPage" => "Settings",
                _ => SelectedNavigationTag
            };

            if (tag != SelectedNavigationTag)
            {
                SelectedNavigationTag = tag;
                NavigationTagChanged?.Invoke(this, tag);
                UpdateBreadcrumbs(tag);
            }
        }

        /// <summary>
        /// Update breadcrumbs based on current page
        /// </summary>
        public void UpdateBreadcrumbs(string currentPage)
        {
            Breadcrumbs.Clear();
            Breadcrumbs.Add("Home");
            
            if (currentPage != "Home")
            {
                Breadcrumbs.Add(currentPage);
            }
        }
    }
}
