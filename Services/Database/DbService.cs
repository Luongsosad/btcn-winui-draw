using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace BTCN.Services.Database
{
    /// <summary>
    /// Database service for initializing and managing database operations
    /// </summary>
    public class DbService : IDbService
    {
        private readonly AppDbContext _context;

        public DbService(AppDbContext context)
        {
            _context = context;
        }

        public async Task InitializeAsync()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("");
                System.Diagnostics.Debug.WriteLine("========================================");
                System.Diagnostics.Debug.WriteLine("DATABASE INITIALIZATION STARTED");
                System.Diagnostics.Debug.WriteLine("========================================");
                
                // Get database path
                var connection = _context.Database.GetConnectionString();
                System.Diagnostics.Debug.WriteLine($"Connection String: {connection}");

                string? dbPath = null;
                if (connection != null)
                {
                    var dataSource = connection.Split(';')
                        .FirstOrDefault(s => s.Trim().StartsWith("Data Source=", StringComparison.OrdinalIgnoreCase));
                    
                    if (dataSource != null)
                    {
                        dbPath = dataSource.Split('=')[1].Trim();
                        System.Diagnostics.Debug.WriteLine($"Database Path: {dbPath}");
                    }
                }

                // Check if tables exist
                bool tablesExist = false;
                try
                {
                    System.Diagnostics.Debug.WriteLine("Checking if Profiles table exists...");
                    var count = await _context.Profiles.CountAsync();
                    tablesExist = true;
                    System.Diagnostics.Debug.WriteLine($"? Database OK with {count} profiles");
                    
                    System.Diagnostics.Debug.WriteLine("");
                    System.Diagnostics.Debug.WriteLine("========================================");
                    System.Diagnostics.Debug.WriteLine("DATABASE INITIALIZATION COMPLETED");
                    System.Diagnostics.Debug.WriteLine("========================================");
                    return; // Database is fine!
                }
                catch
                {
                    System.Diagnostics.Debug.WriteLine("? Profiles table does NOT exist");
                    tablesExist = false;
                }

                // If tables don't exist, we need to recreate
                if (!tablesExist)
                {
                    System.Diagnostics.Debug.WriteLine("");
                    System.Diagnostics.Debug.WriteLine("Tables missing! Need to recreate database...");
                    
                    // Delete existing empty database
                    System.Diagnostics.Debug.WriteLine("Deleting empty database...");
                    await _context.Database.EnsureDeletedAsync();
                    System.Diagnostics.Debug.WriteLine("? Empty database deleted");
                    
                    // Create new database with tables
                    System.Diagnostics.Debug.WriteLine("Creating new database with tables...");
                    await _context.Database.EnsureCreatedAsync();
                    System.Diagnostics.Debug.WriteLine("? New database created");
                    
                    if (dbPath != null && File.Exists(dbPath))
                    {
                        var fileInfo = new FileInfo(dbPath);
                        System.Diagnostics.Debug.WriteLine($"Database Size: {fileInfo.Length} bytes");
                    }
                    
                    // Verify
                    var profileCount = await _context.Profiles.CountAsync();
                    System.Diagnostics.Debug.WriteLine($"? Verified: {profileCount} profiles created");
                    
                    // List all profiles
                    var profiles = await _context.Profiles.ToListAsync();
                    foreach (var profile in profiles)
                    {
                        System.Diagnostics.Debug.WriteLine($"  - ID: {profile.Id}, Name: {profile.Name}, Active: {profile.IsActive}");
                    }
                }

                System.Diagnostics.Debug.WriteLine("");
                System.Diagnostics.Debug.WriteLine("========================================");
                System.Diagnostics.Debug.WriteLine("DATABASE INITIALIZATION COMPLETED");
                System.Diagnostics.Debug.WriteLine("========================================");
                System.Diagnostics.Debug.WriteLine("");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("");
                System.Diagnostics.Debug.WriteLine("========================================");
                System.Diagnostics.Debug.WriteLine("DATABASE INITIALIZATION FAILED");
                System.Diagnostics.Debug.WriteLine("========================================");
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Type: {ex.GetType().Name}");
                System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                System.Diagnostics.Debug.WriteLine("");
                System.Diagnostics.Debug.WriteLine("MANUAL FIX REQUIRED:");
                System.Diagnostics.Debug.WriteLine("1. Close this app completely");
                System.Diagnostics.Debug.WriteLine("2. Delete: %LocalAppData%\\BTCN\\btcn.db");
                System.Diagnostics.Debug.WriteLine("3. Restart the app");
                System.Diagnostics.Debug.WriteLine("========================================");
                System.Diagnostics.Debug.WriteLine("");
                
                throw;
            }
        }
    }
}
