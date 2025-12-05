using System;
using System.Collections.Generic;

namespace BTCN.Models
{
    /// <summary>
    /// Entity model for shape templates
    /// </summary>
    public class Template
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int ProfileId { get; set; }
        public Profile? Profile { get; set; }
        public ICollection<Shape> Shapes { get; set; } = new List<Shape>();
        public int UsageCount { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
