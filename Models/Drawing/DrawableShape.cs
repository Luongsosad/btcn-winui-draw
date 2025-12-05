using System;
using Windows.Foundation;

namespace BTCN.Models.Drawing
{
    /// <summary>
    /// Base class for all drawable shapes
    /// </summary>
    public abstract class DrawableShape
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Type { get; set; } = string.Empty;
        public string StrokeColor { get; set; } = "#000000";
        public double StrokeThickness { get; set; } = 2.0;
        public string StrokeStyle { get; set; } = "Solid";
        public string? FillColor { get; set; }
        
        /// <summary>
        /// Get geometry data as JSON string
        /// </summary>
        public abstract string GetGeometryData();
        
        /// <summary>
        /// Load from geometry data
        /// </summary>
        public abstract void LoadFromGeometryData(string data);
        
        /// <summary>
        /// Convert to database Shape model
        /// </summary>
        public virtual Shape ToModel()
        {
            return new Shape
            {
                Type = Type,
                GeometryData = GetGeometryData(),
                StrokeColor = StrokeColor,
                StrokeThickness = StrokeThickness,
                StrokeStyle = StrokeStyle,
                FillColor = FillColor,
                CreatedAt = DateTime.Now
            };
        }
    }
}
