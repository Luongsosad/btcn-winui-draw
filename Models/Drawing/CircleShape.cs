using System;
using System.Text.Json;
using Windows.Foundation;

namespace BTCN.Models.Drawing
{
    /// <summary>
    /// Circle shape (perfect circle)
    /// </summary>
    public class CircleShape : DrawableShape
    {
        public Point Center { get; set; }
        public double Radius { get; set; }

        public CircleShape()
        {
            Type = Helpers.Constants.ShapeTypes.Circle;
        }

        public override string GetGeometryData()
        {
            return JsonSerializer.Serialize(new
            {
                CenterX = Center.X,
                CenterY = Center.Y,
                Radius
            });
        }

        public override void LoadFromGeometryData(string data)
        {
            var obj = JsonSerializer.Deserialize<JsonElement>(data);
            Center = new Point(obj.GetProperty("CenterX").GetDouble(), obj.GetProperty("CenterY").GetDouble());
            Radius = obj.GetProperty("Radius").GetDouble();
        }
    }

    /// <summary>
    /// Oval/Ellipse shape
    /// </summary>
    public class OvalShape : DrawableShape
    {
        public Point Center { get; set; }
        public double RadiusX { get; set; }
        public double RadiusY { get; set; }

        public OvalShape()
        {
            Type = Helpers.Constants.ShapeTypes.Oval;
        }

        public override string GetGeometryData()
        {
            return JsonSerializer.Serialize(new
            {
                CenterX = Center.X,
                CenterY = Center.Y,
                RadiusX,
                RadiusY
            });
        }

        public override void LoadFromGeometryData(string data)
        {
            var obj = JsonSerializer.Deserialize<JsonElement>(data);
            Center = new Point(obj.GetProperty("CenterX").GetDouble(), obj.GetProperty("CenterY").GetDouble());
            RadiusX = obj.GetProperty("RadiusX").GetDouble();
            RadiusY = obj.GetProperty("RadiusY").GetDouble();
        }
    }
}
