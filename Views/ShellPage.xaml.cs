using BTCN.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace BTCN.Views
{
    /// <summary>
    /// Shell page that hosts the NavigationView and content frame
    /// </summary>
    public sealed partial class ShellPage : Page
    {
        public ShellViewModel ViewModel { get; }

        public ShellPage()
        {
            InitializeComponent();
            ViewModel = App.GetService<ShellViewModel>();
            ViewModel.InitializeNavigation(ContentFrame);
            DataContext = ViewModel;
            
            // Subscribe to navigation tag changes
            ViewModel.NavigationTagChanged += ViewModel_NavigationTagChanged;
            
            // Subscribe to navigation blocked event
            ViewModel.NavigationBlocked += ViewModel_NavigationBlocked;
            
            // Subscribe to frame navigating and navigated events
            ContentFrame.Navigating += ContentFrame_Navigating;
            ContentFrame.Navigated += ContentFrame_Navigated;
            ContentFrame.NavigationStopped += ContentFrame_NavigationStopped;
        }

        private Type? _lastSuccessfulPageType;
        private string? _lastSuccessfulTag;

        private void ContentFrame_Navigating(object sender, NavigatingCancelEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine($">>> ContentFrame navigating to {e.SourcePageType?.Name}, Mode={e.NavigationMode}");
            
            // Check if current page is DrawingPage with unsaved changes
            if (ContentFrame.Content is DrawingPage drawingPage)
            {
                var drawingViewModel = drawingPage.ViewModel;
                
                if (drawingViewModel.HasUnsavedWork())
                {
                    System.Diagnostics.Debug.WriteLine(">>> ShellPage detected unsaved changes in DrawingPage");
                    // Let the DrawingPage's OnNavigatingFrom handle this
                }
            }
        }

        private void ContentFrame_Navigated(object sender, NavigationEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine($">>> ContentFrame navigated to {e.SourcePageType?.Name}");
            
            // Store successful navigation
            _lastSuccessfulPageType = e.SourcePageType;
            
            // Get the tag for this page
            _lastSuccessfulTag = e.SourcePageType?.Name switch
            {
                "HomePage" => "Home",
                "DrawingPage" => "Drawing",
                "ManagementPage" => "Management",
                "SettingsPage" => "Settings",
                _ => _lastSuccessfulTag
            };
        }

        private void ContentFrame_NavigationStopped(object sender, NavigationEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine($">>> ContentFrame navigation stopped/cancelled");
            
            // Navigation was cancelled - restore previous selection
            RestoreNavigationSelection();
        }

        private void RestoreNavigationSelection()
        {
            if (_lastSuccessfulTag != null)
            {
                DispatcherQueue.TryEnqueue(Microsoft.UI.Dispatching.DispatcherQueuePriority.Low, () =>
                {
                    var item = NavigationViewControl.MenuItems
                        .OfType<NavigationViewItem>()
                        .FirstOrDefault(i => i.Tag?.ToString() == _lastSuccessfulTag);
                    
                    if (item != null && NavigationViewControl.SelectedItem != item)
                    {
                        System.Diagnostics.Debug.WriteLine($">>> Restoring navigation selection to {_lastSuccessfulTag}");
                        NavigationViewControl.SelectedItem = item;
                        
                        // Also restore breadcrumb
                        ViewModel.UpdateBreadcrumbs(_lastSuccessfulTag);
                    }
                });
            }
        }

        private async void ViewModel_NavigationBlocked(object? sender, string pageKey)
        {
            // Show dialog informing user they need to select a profile
            var dialog = new ContentDialog
            {
                Title = "Profile Required",
                Content = $"Please select a profile before accessing {pageKey}.",
                CloseButtonText = "OK",
                DefaultButton = ContentDialogButton.Close,
                XamlRoot = this.XamlRoot
            };

            await dialog.ShowAsync();
        }

        private void ViewModel_NavigationTagChanged(object? sender, string tag)
        {
            // Select the corresponding navigation item
            var item = NavigationViewControl.MenuItems
                .OfType<NavigationViewItem>()
                .FirstOrDefault(i => i.Tag?.ToString() == tag);

            if (item != null)
            {
                NavigationViewControl.SelectedItem = item;
            }
        }

        private void NavigationView_BackRequested(NavigationView sender, NavigationViewBackRequestedEventArgs args)
        {
            ViewModel.GoBack();
        }

        private async void NavigationView_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
        {
            if (args.IsSettingsInvoked)
            {
                ViewModel.NavigateToSettings();
            }
            else if (args.InvokedItemContainer is NavigationViewItem item)
            {
                var tag = item.Tag?.ToString();
                if (!string.IsNullOrEmpty(tag))
                {
                    var navigationSucceeded = await ViewModel.NavigateToAsync(tag);
                    
                    if (!navigationSucceeded)
                    {
                        // Navigation was blocked, restore previous selection
                        RestoreNavigationSelection();
                    }
                    else
                    {
                        // After a short delay, check if navigation was successful (for unsaved changes case)
                        await System.Threading.Tasks.Task.Delay(100);
                        
                        if (ContentFrame.Content is DrawingPage && tag != "Drawing")
                        {
                            // Navigation was cancelled, restore selection
                            RestoreNavigationSelection();
                        }
                    }
                }
            }
        }

        private async void BreadcrumbBar_ItemClicked(BreadcrumbBar sender, BreadcrumbBarItemClickedEventArgs args)
        {
            if (args.Index < ViewModel.Breadcrumbs.Count - 1)
            {
                var page = ViewModel.Breadcrumbs[args.Index];
                var navigationSucceeded = await ViewModel.NavigateToAsync(page);
                
                if (!navigationSucceeded)
                {
                    // Navigation was blocked, restore breadcrumb and sidebar
                    RestoreNavigationSelection();
                }
                else
                {
                    // After a short delay, check if navigation was successful (for unsaved changes case)
                    await System.Threading.Tasks.Task.Delay(100);
                    
                    if (ContentFrame.Content is DrawingPage && page != "Drawing")
                    {
                        // Navigation was cancelled, restore breadcrumb and sidebar
                        RestoreNavigationSelection();
                    }
                }
            }
        }
    }
}
