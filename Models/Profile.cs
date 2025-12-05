using System;

namespace BTCN.Models
{
    /// <summary>
    /// Entity model for user profile settings
    /// </summary>
    public class Profile
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Theme { get; set; } = "System"; // Light, Dark, System
        public int DefaultCanvasWidth { get; set; } = 800;
        public int DefaultCanvasHeight { get; set; } = 600;
        public string DefaultCanvasBackground { get; set; } = "#FFFFFF";
        public string DefaultStrokeColor { get; set; } = "#000000";
        public double DefaultStrokeThickness { get; set; } = 2.0;
        public string DefaultStrokeStyle { get; set; } = "Solid"; // Solid, Dashed, Dotted
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public bool IsActive { get; set; }
    }
}
