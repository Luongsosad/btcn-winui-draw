using System;

namespace BTCN.Models
{
    /// <summary>
    /// Entity model for drawn shapes
    /// </summary>
    public class Shape
    {
        public int Id { get; set; }
        public string Type { get; set; } = string.Empty; // Line, Rectangle, Oval, Circle, Triangle, Polygon
        public string GeometryData { get; set; } = string.Empty; // JSON serialized points/coordinates
        public string StrokeColor { get; set; } = "#000000";
        public double StrokeThickness { get; set; } = 2.0;
        public string StrokeStyle { get; set; } = "Solid";
        public string? FillColor { get; set; }
        public int? CanvasId { get; set; }
        public Canvas? Canvas { get; set; }
        public int? TemplateId { get; set; }
        public Template? Template { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
