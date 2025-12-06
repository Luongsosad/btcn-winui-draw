using BTCN.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using System;

namespace BTCN.ViewModels
{
    /// <summary>
    /// ViewModel wrapper for Template entity
    /// </summary>
    public partial class TemplateViewModel : ObservableObject
    {
        [ObservableProperty]
        private int _id;

        [ObservableProperty]
        private string _name = string.Empty;

        [ObservableProperty]
        private string _description = string.Empty;

        [ObservableProperty]
        private int _profileId;

        [ObservableProperty]
        private int _usageCount;

        [ObservableProperty]
        private int _shapeCount;

        [ObservableProperty]
        private DateTime _createdAt = DateTime.Now;

        public void LoadFromModel(Template template)
        {
            Id = template.Id;
            Name = template.Name;
            Description = template.Description;
            ProfileId = template.ProfileId;
            UsageCount = template.UsageCount;
            ShapeCount = template.Shapes?.Count ?? 0;
            CreatedAt = template.CreatedAt;
        }

        public Template ToModel()
        {
            return new Template
            {
                Id = Id,
                Name = Name,
                Description = Description,
                ProfileId = ProfileId,
                UsageCount = UsageCount,
                CreatedAt = CreatedAt
            };
        }
    }
}
