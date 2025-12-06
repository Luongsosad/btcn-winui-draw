using BTCN.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using System;

namespace BTCN.ViewModels
{
    /// <summary>
    /// ViewModel wrapper for Canvas entity
    /// </summary>
    public partial class CanvasViewModel : ObservableObject
    {
        [ObservableProperty]
        private int _id;

        [ObservableProperty]
        private string _name = string.Empty;

        [ObservableProperty]
        private int _width;

        [ObservableProperty]
        private int _height;

        [ObservableProperty]
        private string _backgroundColor = "#FFFFFF";

        [ObservableProperty]
        private int _profileId;

        [ObservableProperty]
        private int _shapeCount;

        [ObservableProperty]
        private DateTime _createdAt = DateTime.Now;

        [ObservableProperty]
        private DateTime _updatedAt = DateTime.Now;

        public void LoadFromModel(Canvas canvas)
        {
            Id = canvas.Id;
            Name = canvas.Name;
            Width = canvas.Width;
            Height = canvas.Height;
            BackgroundColor = canvas.BackgroundColor;
            ProfileId = canvas.ProfileId;
            ShapeCount = canvas.Shapes?.Count ?? 0;
            CreatedAt = canvas.CreatedAt;
            UpdatedAt = canvas.UpdatedAt;
        }

        public Canvas ToModel()
        {
            return new Canvas
            {
                Id = Id,
                Name = Name,
                Width = Width,
                Height = Height,
                BackgroundColor = BackgroundColor,
                ProfileId = ProfileId,
                CreatedAt = CreatedAt,
                UpdatedAt = UpdatedAt
            };
        }
    }
}
