using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace BTCN.Models
{
    /// <summary>
    /// Entity model for canvas/drawing board
    /// </summary>
    public class Canvas
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Width { get; set; }
        public int Height { get; set; }
        public string BackgroundColor { get; set; } = "#FFFFFF";
        public int ProfileId { get; set; }
        public Profile? Profile { get; set; }
        public ICollection<Shape> Shapes { get; set; } = new List<Shape>();
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// Not mapped to database - for UI display only
        /// </summary>
        [NotMapped]
        public int ShapeCount { get; set; }
    }
}
