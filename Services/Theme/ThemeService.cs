using Microsoft.UI.Xaml;
using System;
using System.Threading.Tasks;
using Windows.Storage;

namespace BTCN.Services.Theme
{
    /// <summary>
    /// Service for managing application theme
    /// </summary>
    public class ThemeService : IThemeService
    {
        private const string ThemeSettingKey = "AppTheme";
        private string _currentTheme = Helpers.Constants.Themes.System;

        public string CurrentTheme => _currentTheme;

        public event EventHandler<string>? ThemeChanged;

        /// <summary>
        /// Initialize theme from saved settings
        /// </summary>
        public async Task InitializeAsync()
        {
            try
            {
                var localSettings = ApplicationData.Current.LocalSettings;
                if (localSettings.Values.ContainsKey(ThemeSettingKey))
                {
                    _currentTheme = localSettings.Values[ThemeSettingKey]?.ToString() ?? Helpers.Constants.Themes.System;
                }
                else
                {
                    _currentTheme = Helpers.Constants.Themes.System;
                }

                await ApplyThemeAsync(_currentTheme);
            }
            catch
            {
                // If initialization fails, use system default
                _currentTheme = Helpers.Constants.Themes.System;
                await ApplyThemeAsync(_currentTheme);
            }
        }

        /// <summary>
        /// Set and apply a new theme
        /// </summary>
        public async Task SetThemeAsync(string theme)
        {
            if (_currentTheme == theme)
                return;

            _currentTheme = theme;

            // Save to local settings
            var localSettings = ApplicationData.Current.LocalSettings;
            localSettings.Values[ThemeSettingKey] = theme;

            await ApplyThemeAsync(theme);

            ThemeChanged?.Invoke(this, theme);
        }

        /// <summary>
        /// Apply theme to the application
        /// </summary>
        private async Task ApplyThemeAsync(string theme)
        {
            await App.MainWindow.DispatcherQueue.EnqueueAsync(() =>
            {
                if (App.MainWindow.Content is FrameworkElement rootElement)
                {
                    rootElement.RequestedTheme = theme switch
                    {
                        Helpers.Constants.Themes.Light => ElementTheme.Light,
                        Helpers.Constants.Themes.Dark => ElementTheme.Dark,
                        _ => ElementTheme.Default
                    };
                }
            });
        }

        /// <summary>
        /// Get ElementTheme from string
        /// </summary>
        public ElementTheme GetElementTheme(string theme)
        {
            return theme switch
            {
                Helpers.Constants.Themes.Light => ElementTheme.Light,
                Helpers.Constants.Themes.Dark => ElementTheme.Dark,
                _ => ElementTheme.Default
            };
        }
    }

    /// <summary>
    /// Extension method for DispatcherQueue
    /// </summary>
    public static class DispatcherQueueExtensions
    {
        public static Task EnqueueAsync(this Microsoft.UI.Dispatching.DispatcherQueue dispatcher, Action action)
        {
            var tcs = new TaskCompletionSource<bool>();
            
            dispatcher.TryEnqueue(() =>
            {
                try
                {
                    action();
                    tcs.SetResult(true);
                }
                catch (Exception ex)
                {
                    tcs.SetException(ex);
                }
            });

            return tcs.Task;
        }
    }
}
