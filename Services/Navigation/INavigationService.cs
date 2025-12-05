using System;

namespace BTCN.Services.Navigation
{
    /// <summary>
    /// Navigation service interface for page navigation
    /// </summary>
    public interface INavigationService
    {
        bool CanGoBack { get; }
        void NavigateTo(Type pageType, object? parameter = null);
        void GoBack();
    }
}
