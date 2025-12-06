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
using BTCN.Services.Profile;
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

            // Database - Ensure directory exists
            var appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var dbFolder = System.IO.Path.Combine(appDataPath, "BTCN");
            
            // Create directory if it doesn't exist
            if (!System.IO.Directory.Exists(dbFolder))
            {
                System.IO.Directory.CreateDirectory(dbFolder);
            }

            var dbPath = System.IO.Path.Combine(dbFolder, Helpers.Constants.DatabaseFilename);
            
            System.Diagnostics.Debug.WriteLine($">>> App: Configuring database path: {dbPath}");

            // Use SINGLETON DbContext instead of Scoped to avoid scope issues
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite($"Data Source={dbPath}"), 
                ServiceLifetime.Singleton);  // ← SINGLETON instead of Scoped

            services.AddSingleton<IDbService, DbService>();  // ← SINGLETON
            services.AddSingleton<IProfileService, ProfileService>();  // ← SINGLETON
            services.AddSingleton<IDrawingService, DrawingService>();  // ← SINGLETON
            services.AddSingleton<Services.Template.ITemplateService, Services.Template.TemplateService>();  // ← SINGLETON
            services.AddSingleton<Services.Statistics.IStatisticsService, Services.Statistics.StatisticsService>();  // ← SINGLETON

            // Services - Register as singletons
            services.AddSingleton<NavigationService>();
            services.AddSingleton<ThemeService>();

            // ViewModels - Register as transient
            services.AddTransient<ShellViewModel>();
            services.AddTransient<HomeViewModel>();
            services.AddTransient<ProfileListViewModel>();
            services.AddTransient<DrawingViewModel>();
            services.AddTransient<ManagementViewModel>();
            services.AddTransient<DashboardViewModel>();
            services.AddTransient<CanvasListViewModel>();
            services.AddTransient<TemplateLibraryViewModel>();

            Services = services.BuildServiceProvider();
            
            System.Diagnostics.Debug.WriteLine(">>> App: Service configuration completed");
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
            try
            {
                System.Diagnostics.Debug.WriteLine(">>> App: OnLaunched started");
                
                _window = new MainWindow();
                MainWindow = _window;

                System.Diagnostics.Debug.WriteLine(">>> App: MainWindow created");

                // Initialize database
                await InitializeDatabaseAsync();

                System.Diagnostics.Debug.WriteLine(">>> App: Database initialized");

                // Initialize theme
                await InitializeThemeAsync();

                System.Diagnostics.Debug.WriteLine(">>> App: Theme initialized");

                _window.Activate();
                
                System.Diagnostics.Debug.WriteLine(">>> App: Window activated");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($">>> App: OnLaunched CRASHED!");
                System.Diagnostics.Debug.WriteLine($">>> Exception: {ex.GetType().Name}");
                System.Diagnostics.Debug.WriteLine($">>> Message: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($">>> Stack: {ex.StackTrace}");
                
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($">>> Inner Exception: {ex.InnerException.Message}");
                }
                
                throw;
            }
        }

        /// <summary>
        /// Initialize database on app startup
        /// </summary>
        private async System.Threading.Tasks.Task InitializeDatabaseAsync()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine(">>> App: Starting database initialization...");
                
                // Create a NEW scope for database initialization
                using var scope = Services.CreateScope();
                var dbService = scope.ServiceProvider.GetRequiredService<IDbService>();
                
                System.Diagnostics.Debug.WriteLine(">>> App: DbService obtained, calling InitializeAsync...");
                await dbService.InitializeAsync();
                
                System.Diagnostics.Debug.WriteLine(">>> App: Database initialization completed successfully");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(">>> App: Database initialization FAILED!");
                System.Diagnostics.Debug.WriteLine($">>> App Error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($">>> App Stack: {ex.StackTrace}");
                
                // Show error to user
                await ShowDatabaseErrorAsync(ex);
            }
        }

        /// <summary>
        /// Show database error to user
        /// </summary>
        private async System.Threading.Tasks.Task ShowDatabaseErrorAsync(Exception ex)
        {
            try
            {
                if (MainWindow?.Content is Microsoft.UI.Xaml.UIElement root)
                {
                    var dialog = new Microsoft.UI.Xaml.Controls.ContentDialog
                    {
                        Title = "Database Error",
                        Content = $"Failed to initialize database:\n\n{ex.Message}\n\nPlease try:\n1. Close the app\n2. Delete: %LocalAppData%\\BTCN\\btcn.db\n3. Restart the app",
                        CloseButtonText = "OK",
                        XamlRoot = root.XamlRoot
                    };

                    await dialog.ShowAsync();
                }
            }
            catch
            {
                // If we can't show dialog, just log
                System.Diagnostics.Debug.WriteLine("Could not show error dialog");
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
