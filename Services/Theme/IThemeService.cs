using System.Threading.Tasks;

namespace BTCN.Services.Theme
{
    /// <summary>
    /// Theme service interface for managing app theme
    /// </summary>
    public interface IThemeService
    {
        string CurrentTheme { get; }
        Task InitializeAsync();
        Task SetThemeAsync(string theme);
    }
}
