using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.UI.Xaml.Shapes;
using Windows.ApplicationModel;
using Windows.ApplicationModel.Activation;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using BTCN.Services.Database;
using BTCN.Services.Navigation;
using BTCN.Services.Theme;
using BTCN.Services.Drawing;
using BTCN.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace BTCN
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : Application
    {
        private Window? _window;
        public static IServiceProvider Services { get; private set; } = null!;
        public static Window MainWindow { get; private set; } = null!;

        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
        public App()
        {
            InitializeComponent();
            ConfigureServices();
        }

        /// <summary>
        /// Configure Dependency Injection services
        /// </summary>
        private void ConfigureServices()
        {
            var services = new ServiceCollection();

            // Database
            var dbPath = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "BTCN",
                Helpers.Constants.DatabaseFilename);

            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite($"Data Source={dbPath}"));

            services.AddScoped<IDbService, DbService>();

            // Services - Register as singletons
            services.AddSingleton<NavigationService>();
            services.AddSingleton<ThemeService>();
            // services.AddScoped<IDrawingService, DrawingService>(); // Will implement in Step 4

            // ViewModels - Register as transient
            services.AddTransient<ShellViewModel>();

            Services = services.BuildServiceProvider();
        }

        /// <summary>
        /// Get a service from the DI container
        /// </summary>
        public static T GetService<T>() where T : class
        {
            return Services.GetRequiredService<T>();
        }

        /// <summary>
        /// Invoked when the application is launched.
        /// </summary>
        /// <param name="args">Details about the launch request and process.</param>
        protected override async void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            _window = new MainWindow();
            MainWindow = _window;

            // Initialize database
            await InitializeDatabaseAsync();

            // Initialize theme
            await InitializeThemeAsync();

            _window.Activate();
        }

        /// <summary>
        /// Initialize database on app startup
        /// </summary>
        private async System.Threading.Tasks.Task InitializeDatabaseAsync()
        {
            try
            {
                using var scope = Services.CreateScope();
                var dbService = scope.ServiceProvider.GetRequiredService<IDbService>();
                await dbService.InitializeAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Database initialization failed: {ex.Message}");
                // In production, show user-friendly error dialog
            }
        }

        /// <summary>
        /// Initialize theme on app startup
        /// </summary>
        private async System.Threading.Tasks.Task InitializeThemeAsync()
        {
            try
            {
                var themeService = GetService<ThemeService>();
                await themeService.InitializeAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Theme initialization failed: {ex.Message}");
            }
        }
    }
}
