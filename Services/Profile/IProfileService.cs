using BTCN.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BTCN.Services.Profile
{
    /// <summary>
    /// Interface for Profile service operations
    /// </summary>
    public interface IProfileService
    {
        Task<List<Models.Profile>> GetAllProfilesAsync();
        Task<Models.Profile?> GetProfileByIdAsync(int id);
        Task<Models.Profile?> GetActiveProfileAsync();
        Task<Models.Profile> CreateProfileAsync(Models.Profile profile);
        Task<Models.Profile> UpdateProfileAsync(Models.Profile profile);
        Task<bool> DeleteProfileAsync(int id);
        Task<bool> SetActiveProfileAsync(int id);
        Task<bool> ClearActiveProfileAsync();
        Task<bool> ValidateProfileAsync(Models.Profile profile);
    }
}
