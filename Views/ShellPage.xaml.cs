using BTCN.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Linq;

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

        private void NavigationView_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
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
                    ViewModel.NavigateTo(tag);
                }
            }
        }

        private void BreadcrumbBar_ItemClicked(BreadcrumbBar sender, BreadcrumbBarItemClickedEventArgs args)
        {
            if (args.Index < ViewModel.Breadcrumbs.Count - 1)
            {
                var page = ViewModel.Breadcrumbs[args.Index];
                ViewModel.NavigateToBreadcrumb(page);
            }
        }
    }
}
