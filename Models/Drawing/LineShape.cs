using System.Text.Json;
using Windows.Foundation;

namespace BTCN.Models.Drawing
{
    /// <summary>
    /// Line shape
    /// </summary>
    public class LineShape : DrawableShape
    {
        public Point StartPoint { get; set; }
        public Point EndPoint { get; set; }

        public LineShape()
        {
            Type = Helpers.Constants.ShapeTypes.Line;
        }

        public override string GetGeometryData()
        {
            return JsonSerializer.Serialize(new
            {
                StartX = StartPoint.X,
                StartY = StartPoint.Y,
                EndX = EndPoint.X,
                EndY = EndPoint.Y
            });
        }

        public override void LoadFromGeometryData(string data)
        {
            var obj = JsonSerializer.Deserialize<dynamic>(data);
            if (obj != null)
            {
                StartPoint = new Point(obj.StartX, obj.StartY);
                EndPoint = new Point(obj.EndX, obj.EndY);
            }
        }
    }
}
