using BTCN.Models;
using BTCN.Services.Database;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BTCN.Services.Profile
{
    /// <summary>
    /// Service for managing Profile operations
    /// </summary>
    public class ProfileService : IProfileService
    {
        private readonly AppDbContext _context;

        public ProfileService(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Get all profiles
        /// </summary>
        public async Task<List<Models.Profile>> GetAllProfilesAsync()
        {
            try
            {
                return await _context.Profiles
                    .OrderByDescending(p => p.IsActive)
                    .ThenByDescending(p => p.UpdatedAt)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting profiles: {ex.Message}");
                return new List<Models.Profile>();
            }
        }

        /// <summary>
        /// Get profile by ID
        /// </summary>
        public async Task<Models.Profile?> GetProfileByIdAsync(int id)
        {
            try
            {
                return await _context.Profiles.FindAsync(id);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting profile {id}: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Get the currently active profile
        /// </summary>
        public async Task<Models.Profile?> GetActiveProfileAsync()
        {
            try
            {
                return await _context.Profiles
                    .FirstOrDefaultAsync(p => p.IsActive);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting active profile: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Create a new profile
        /// </summary>
        public async Task<Models.Profile> CreateProfileAsync(Models.Profile profile)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("");
                System.Diagnostics.Debug.WriteLine("=== CREATE PROFILE STARTED ===");
                System.Diagnostics.Debug.WriteLine($"Profile Name: {profile.Name}");
                System.Diagnostics.Debug.WriteLine($"Profile Theme: {profile.Theme}");
                
                // Validate
                System.Diagnostics.Debug.WriteLine("Validating profile...");
                if (!await ValidateProfileAsync(profile))
                {
                    System.Diagnostics.Debug.WriteLine("? Validation failed");
                    throw new ArgumentException("Invalid profile data");
                }
                System.Diagnostics.Debug.WriteLine("? Validation passed");

                // Set timestamps
                profile.CreatedAt = DateTime.Now;
                profile.UpdatedAt = DateTime.Now;

                // If this is the first profile or marked as active, set as active
                System.Diagnostics.Debug.WriteLine("Checking existing profiles...");
                var hasProfiles = await _context.Profiles.AnyAsync();
                System.Diagnostics.Debug.WriteLine($"Has existing profiles: {hasProfiles}");
                
                if (!hasProfiles || profile.IsActive)
                {
                    System.Diagnostics.Debug.WriteLine("Deactivating all profiles...");
                    await DeactivateAllProfilesAsync();
                    profile.IsActive = true;
                    System.Diagnostics.Debug.WriteLine("? Profile set as active");
                }

                System.Diagnostics.Debug.WriteLine("Adding profile to context...");
                _context.Profiles.Add(profile);
                
                System.Diagnostics.Debug.WriteLine("Saving changes...");
                await _context.SaveChangesAsync();
                
                System.Diagnostics.Debug.WriteLine($"? Profile created with ID: {profile.Id}");
                System.Diagnostics.Debug.WriteLine("=== CREATE PROFILE COMPLETED ===");
                System.Diagnostics.Debug.WriteLine("");

                return profile;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("");
                System.Diagnostics.Debug.WriteLine("=== CREATE PROFILE FAILED ===");
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Type: {ex.GetType().Name}");
                
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                    System.Diagnostics.Debug.WriteLine($"Inner Type: {ex.InnerException.GetType().Name}");
                }
                
                System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
                System.Diagnostics.Debug.WriteLine("==============================");
                System.Diagnostics.Debug.WriteLine("");
                
                throw;
            }
        }

        /// <summary>
        /// Update an existing profile
        /// </summary>
        public async Task<Models.Profile> UpdateProfileAsync(Models.Profile profile)
        {
            try
            {
                // Validate
                if (!await ValidateProfileAsync(profile))
                {
                    throw new ArgumentException("Invalid profile data");
                }

                var existing = await _context.Profiles.FindAsync(profile.Id);
                if (existing == null)
                {
                    throw new ArgumentException("Profile not found");
                }

                // Update properties
                existing.Name = profile.Name;
                existing.Theme = profile.Theme;
                existing.DefaultCanvasWidth = profile.DefaultCanvasWidth;
                existing.DefaultCanvasHeight = profile.DefaultCanvasHeight;
                existing.DefaultCanvasBackground = profile.DefaultCanvasBackground;
                existing.DefaultStrokeColor = profile.DefaultStrokeColor;
                existing.DefaultStrokeThickness = profile.DefaultStrokeThickness;
                existing.DefaultStrokeStyle = profile.DefaultStrokeStyle;
                existing.UpdatedAt = DateTime.Now;

                // Handle active status change
                if (profile.IsActive && !existing.IsActive)
                {
                    await DeactivateAllProfilesAsync();
                    existing.IsActive = true;
                }

                await _context.SaveChangesAsync();
                return existing;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating profile: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Delete a profile
        /// </summary>
        public async Task<bool> DeleteProfileAsync(int id)
        {
            try
            {
                var profile = await _context.Profiles.FindAsync(id);
                if (profile == null)
                {
                    return false;
                }

                // Don't allow deleting the last profile
                var profileCount = await _context.Profiles.CountAsync();
                if (profileCount <= 1)
                {
                    throw new InvalidOperationException("Cannot delete the last profile");
                }

                // If deleting active profile, activate another one
                if (profile.IsActive)
                {
                    var anotherProfile = await _context.Profiles
                        .Where(p => p.Id != id)
                        .FirstOrDefaultAsync();
                    
                    if (anotherProfile != null)
                    {
                        anotherProfile.IsActive = true;
                    }
                }

                _context.Profiles.Remove(profile);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error deleting profile: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Set a profile as active
        /// </summary>
        public async Task<bool> SetActiveProfileAsync(int id)
        {
            try
            {
                var profile = await _context.Profiles.FindAsync(id);
                if (profile == null)
                {
                    return false;
                }

                await DeactivateAllProfilesAsync();
                profile.IsActive = true;
                await _context.SaveChangesAsync();
                
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error setting active profile: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Clear the active profile
        /// </summary>
        public async Task<bool> ClearActiveProfileAsync()
        {
            try
            {
                await DeactivateAllProfilesAsync();
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error clearing active profile: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Validate profile data
        /// </summary>
        public async Task<bool> ValidateProfileAsync(Models.Profile profile)
        {
            // Name is required
            if (string.IsNullOrWhiteSpace(profile.Name))
            {
                return false;
            }

            // Name must be unique (except for the same profile)
            var existingWithName = await _context.Profiles
                .FirstOrDefaultAsync(p => p.Name == profile.Name && p.Id != profile.Id);
            
            if (existingWithName != null)
            {
                return false;
            }

            // Canvas dimensions must be positive
            if (profile.DefaultCanvasWidth <= 0 || profile.DefaultCanvasHeight <= 0)
            {
                return false;
            }

            // Stroke thickness must be positive
            if (profile.DefaultStrokeThickness <= 0)
            {
                return false;
            }

            // Theme must be valid
            var validThemes = new[] { 
                Helpers.Constants.Themes.Light, 
                Helpers.Constants.Themes.Dark, 
                Helpers.Constants.Themes.System 
            };
            
            if (!validThemes.Contains(profile.Theme))
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// Deactivate all profiles
        /// </summary>
        private async Task DeactivateAllProfilesAsync()
        {
            var activeProfiles = await _context.Profiles
                .Where(p => p.IsActive)
                .ToListAsync();

            foreach (var profile in activeProfiles)
            {
                profile.IsActive = false;
            }
        }
    }
}
