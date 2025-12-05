using BTCN.Services.Theme;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Linq;

namespace BTCN.Views
{
    public sealed partial class SettingsPage : Page
    {
        private readonly ThemeService _themeService;

        public SettingsPage()
        {
            InitializeComponent();
            _themeService = App.GetService<ThemeService>();
            LoadCurrentTheme();
        }

        private void LoadCurrentTheme()
        {
            var currentTheme = _themeService.CurrentTheme;
            var radioButton = ThemeRadioButtons.Items
                .OfType<RadioButton>()
                .FirstOrDefault(rb => rb.Tag?.ToString() == currentTheme);

            if (radioButton != null)
            {
                radioButton.IsChecked = true;
            }
        }

        private async void ThemeRadioButtons_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ThemeRadioButtons.SelectedItem is RadioButton radioButton)
            {
                var theme = radioButton.Tag?.ToString() ?? Helpers.Constants.Themes.System;
                await _themeService.SetThemeAsync(theme);
            }
        }
    }
}
