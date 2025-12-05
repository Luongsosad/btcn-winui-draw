using CommunityToolkit.Mvvm.ComponentModel;
using System.ComponentModel;

namespace BTCN.ViewModels
{
    /// <summary>
    /// Base ViewModel class for all ViewModels in the application
    /// Inherits from ObservableObject for INotifyPropertyChanged support
    /// </summary>
    public abstract class BaseViewModel : ObservableObject
    {
        private bool _isBusy;
        private string _title = string.Empty;

        public bool IsBusy
        {
            get => _isBusy;
            set => SetProperty(ref _isBusy, value);
        }

        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        /// <summary>
        /// Called when the view model is initialized
        /// </summary>
        public virtual void OnNavigatedTo(object? parameter = null)
        {
        }

        /// <summary>
        /// Called when navigating away from the view model
        /// </summary>
        public virtual void OnNavigatedFrom()
        {
        }
    }
}
