using System;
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
                // Ensure database is created and migrations are applied
                await _context.Database.MigrateAsync();
            }
            catch (Exception ex)
            {
                // Log error (in production, use proper logging)
                System.Diagnostics.Debug.WriteLine($"Database initialization error: {ex.Message}");
                throw;
            }
        }
    }
}
