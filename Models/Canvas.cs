using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;

namespace BTCN.Models
{
    /// <summary>
    /// Entity model for canvas/drawing board
    /// </summary>
    public class Canvas : INotifyPropertyChanged
    {
        private int _id;
        private string _name = string.Empty;
        private int _width;
        private int _height;
        private string _backgroundColor = "#FFFFFF";
        private int _profileId;
        private DateTime _updatedAt = DateTime.Now;

        public int Id
        {
            get => _id;
            set => SetField(ref _id, value);
        }

        public string Name
        {
            get => _name;
            set => SetField(ref _name, value);
        }

        public int Width
        {
            get => _width;
            set => SetField(ref _width, value);
        }

        public int Height
        {
            get => _height;
            set => SetField(ref _height, value);
        }

        public string BackgroundColor
        {
            get => _backgroundColor;
            set => SetField(ref _backgroundColor, value);
        }

        public int ProfileId
        {
            get => _profileId;
            set => SetField(ref _profileId, value);
        }

        public Profile? Profile { get; set; }
        public ICollection<Shape> Shapes { get; set; } = new List<Shape>();
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt
        {
            get => _updatedAt;
            set => SetField(ref _updatedAt, value);
        }

        /// <summary>
        /// Not mapped to database - for UI display only
        /// </summary>
        [NotMapped]
        public int ShapeCount { get; set; }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return false;
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
