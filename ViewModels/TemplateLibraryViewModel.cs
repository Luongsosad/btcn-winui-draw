using BTCN.Services.Profile;
using BTCN.Services.Template;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace BTCN.ViewModels
{
    /// <summary>
    /// ViewModel for Template Library management
    /// </summary>
    public partial class TemplateLibraryViewModel : BaseViewModel
    {
        private readonly ITemplateService _templateService;
        private readonly IProfileService _profileService;

        [ObservableProperty]
        private ObservableCollection<TemplateViewModel> _templates = new();

        [ObservableProperty]
        private TemplateViewModel? _selectedTemplate;

        [ObservableProperty]
        private bool _hasTemplates;

        public TemplateLibraryViewModel(ITemplateService templateService, IProfileService profileService)
        {
            _templateService = templateService;
            _profileService = profileService;
            Title = "Template Library";
        }

        [RelayCommand]
        private async Task LoadTemplatesAsync()
        {
            try
            {
                IsBusy = true;

                var activeProfile = await _profileService.GetActiveProfileAsync();
                if (activeProfile == null)
                {
                    Templates.Clear();
                    HasTemplates = false;
                    return;
                }

                var templateList = await _templateService.GetAllTemplatesAsync(activeProfile.Id);
                
                Templates.Clear();
                foreach (var template in templateList)
                {
                    var vm = new TemplateViewModel();
                    vm.LoadFromModel(template);
                    Templates.Add(vm);
                }

                HasTemplates = Templates.Any();
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading templates: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task DeleteTemplateAsync(TemplateViewModel? template)
        {
            if (template == null) return;

            try
            {
                var success = await _templateService.DeleteTemplateAsync(template.Id);
                if (success)
                {
                    Templates.Remove(template);
                    HasTemplates = Templates.Any();
                }
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error deleting template: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task RefreshAsync()
        {
            await LoadTemplatesAsync();
        }
    }
}
