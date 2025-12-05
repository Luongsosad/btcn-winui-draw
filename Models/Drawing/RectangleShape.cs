using System.Text.Json;
using Windows.Foundation;

namespace BTCN.Models.Drawing
{
    /// <summary>
    /// Rectangle shape
    /// </summary>
    public class RectangleShape : DrawableShape
    {
        public Point TopLeft { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }

        public RectangleShape()
        {
            Type = Helpers.Constants.ShapeTypes.Rectangle;
        }

        public override string GetGeometryData()
        {
            return JsonSerializer.Serialize(new
            {
                X = TopLeft.X,
                Y = TopLeft.Y,
                Width,
                Height
            });
        }

        public override void LoadFromGeometryData(string data)
        {
            var obj = JsonSerializer.Deserialize<JsonElement>(data);
            TopLeft = new Point(obj.GetProperty("X").GetDouble(), obj.GetProperty("Y").GetDouble());
            Width = obj.GetProperty("Width").GetDouble();
            Height = obj.GetProperty("Height").GetDouble();
        }
    }
}
