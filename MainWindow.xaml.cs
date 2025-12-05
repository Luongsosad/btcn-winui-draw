using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Microsoft.UI.Windowing;
using WinRT.Interop;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace BTCN
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        private AppWindow _appWindow;

        public MainWindow()
        {
            InitializeComponent();
            
            // Get AppWindow for this Window
            IntPtr hWnd = WindowNative.GetWindowHandle(this);
            WindowId windowId = Win32Interop.GetWindowIdFromWindow(hWnd);
            _appWindow = AppWindow.GetFromWindowId(windowId);

            // Setup custom title bar
            SetupTitleBar();

            // Set window size
            _appWindow.Resize(new Windows.Graphics.SizeInt32(1280, 800));

            // Navigate to ShellPage
            RootFrame.Navigate(typeof(Views.ShellPage));
        }

        private void SetupTitleBar()
        {
            // Check if we can customize the title bar
            if (AppWindowTitleBar.IsCustomizationSupported())
            {
                var titleBar = _appWindow.TitleBar;
                
                // Set title bar to custom mode
                titleBar.ExtendsContentIntoTitleBar = true;

                // Set the title bar control
                SetTitleBar(AppTitleBar);

                // Set colors
                UpdateTitleBarColors();
            }
            else
            {
                // Fallback for systems that don't support custom title bars
                AppTitleBar.Visibility = Visibility.Collapsed;
            }
        }

        private void UpdateTitleBarColors()
        {
            var titleBar = _appWindow.TitleBar;
            
            // Set colors based on theme
            titleBar.ButtonBackgroundColor = Colors.Transparent;
            titleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
            titleBar.ButtonHoverBackgroundColor = Microsoft.UI.Colors.LightGray;
            titleBar.ButtonPressedBackgroundColor = Microsoft.UI.Colors.Gray;
        }
    }
}
