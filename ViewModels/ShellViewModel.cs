using BTCN.Services.Navigation;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.ObjectModel;

namespace BTCN.ViewModels
{
    /// <summary>
    /// ViewModel for the Shell page
    /// </summary>
    public partial class ShellViewModel : BaseViewModel
    {
        private readonly NavigationService _navigationService;

        [ObservableProperty]
        private bool _canGoBack;

        [ObservableProperty]
        private ObservableCollection<string> _breadcrumbs = new();

        public ShellViewModel(NavigationService navigationService)
        {
            _navigationService = navigationService;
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
            UpdateBreadcrumbs(pageKey);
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

        private void UpdateBreadcrumbs(string currentPage)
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
