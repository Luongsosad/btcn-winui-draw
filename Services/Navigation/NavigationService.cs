using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using System;
using System.Collections.Generic;

namespace BTCN.Services.Navigation
{
    /// <summary>
    /// Service for handling navigation between pages
    /// </summary>
    public class NavigationService : INavigationService
    {
        private Frame? _frame;
        private readonly Dictionary<string, Type> _pages = new();

        public bool CanGoBack => _frame?.CanGoBack ?? false;

        public Frame? Frame
        {
            get => _frame;
            set
            {
                _frame = value;
                if (_frame != null)
                {
                    _frame.Navigated += OnNavigated;
                }
            }
        }

        public event EventHandler<bool>? NavigationChanged;
        public event EventHandler<Type>? PageNavigated;

        /// <summary>
        /// Register a page type with a key
        /// </summary>
        public void RegisterPage(string key, Type pageType)
        {
            _pages[key] = pageType;
        }

        /// <summary>
        /// Navigate to a page by type
        /// </summary>
        public void NavigateTo(Type pageType, object? parameter = null)
        {
            if (_frame == null)
            {
                throw new InvalidOperationException("Navigation frame is not set");
            }

            _frame.Navigate(pageType, parameter, new EntranceNavigationTransitionInfo());
        }

        /// <summary>
        /// Navigate to a page by key
        /// </summary>
        public void NavigateTo(string pageKey, object? parameter = null)
        {
            if (!_pages.ContainsKey(pageKey))
            {
                throw new ArgumentException($"Page with key '{pageKey}' is not registered");
            }

            NavigateTo(_pages[pageKey], parameter);
        }

        /// <summary>
        /// Go back to previous page
        /// </summary>
        public void GoBack()
        {
            if (_frame?.CanGoBack == true)
            {
                _frame.GoBack();
            }
        }

        /// <summary>
        /// Clear navigation history
        /// </summary>
        public void ClearBackStack()
        {
            if (_frame != null)
            {
                _frame.BackStack.Clear();
                NavigationChanged?.Invoke(this, CanGoBack);
            }
        }

        private void OnNavigated(object sender, Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
        {
            NavigationChanged?.Invoke(this, CanGoBack);
            
            // Raise PageNavigated event with the page type
            if (e.SourcePageType != null)
            {
                PageNavigated?.Invoke(this, e.SourcePageType);
            }
        }
    }
}
