using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Windows.Foundation;

namespace BTCN.Models.Drawing
{
    /// <summary>
    /// Triangle shape
    /// </summary>
    public class TriangleShape : DrawableShape
    {
        public Point Point1 { get; set; }
        public Point Point2 { get; set; }
        public Point Point3 { get; set; }

        public TriangleShape()
        {
            Type = Helpers.Constants.ShapeTypes.Triangle;
        }

        public override string GetGeometryData()
        {
            return JsonSerializer.Serialize(new
            {
                Point1X = Point1.X,
                Point1Y = Point1.Y,
                Point2X = Point2.X,
                Point2Y = Point2.Y,
                Point3X = Point3.X,
                Point3Y = Point3.Y
            });
        }

        public override void LoadFromGeometryData(string data)
        {
            var obj = JsonSerializer.Deserialize<JsonElement>(data);
            Point1 = new Point(obj.GetProperty("Point1X").GetDouble(), obj.GetProperty("Point1Y").GetDouble());
            Point2 = new Point(obj.GetProperty("Point2X").GetDouble(), obj.GetProperty("Point2Y").GetDouble());
            Point3 = new Point(obj.GetProperty("Point3X").GetDouble(), obj.GetProperty("Point3Y").GetDouble());
        }
    }

    /// <summary>
    /// Polygon shape (n points)
    /// </summary>
    public class PolygonShape : DrawableShape
    {
        public List<Point> Points { get; set; } = new();

        public PolygonShape()
        {
            Type = Helpers.Constants.ShapeTypes.Polygon;
        }

        public override string GetGeometryData()
        {
            return JsonSerializer.Serialize(new
            {
                Points = Points.Select(p => new { X = p.X, Y = p.Y }).ToList()
            });
        }

        public override void LoadFromGeometryData(string data)
        {
            var obj = JsonSerializer.Deserialize<JsonElement>(data);
            Points.Clear();
            foreach (var point in obj.GetProperty("Points").EnumerateArray())
            {
                Points.Add(new Point(point.GetProperty("X").GetDouble(), point.GetProperty("Y").GetDouble()));
            }
        }
    }
}
