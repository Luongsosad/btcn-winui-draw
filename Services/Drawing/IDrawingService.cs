using BTCN.Models.Drawing;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BTCN.Services.Drawing
{
    /// <summary>
    /// Interface for drawing service operations
    /// </summary>
    public interface IDrawingService
    {
        Task<Models.Canvas?> CreateCanvasAsync(Models.Canvas canvas);
        Task<Models.Canvas?> GetCanvasAsync(int id);
        Task<List<Models.Canvas>> GetCanvasesForProfileAsync(int profileId);
        Task<bool> UpdateCanvasAsync(Models.Canvas canvas);
        Task<bool> DeleteCanvasAsync(int id);
        
        Task<bool> SaveShapeAsync(int canvasId, DrawableShape shape);
        Task<List<DrawableShape>> GetShapesForCanvasAsync(int canvasId);
        Task<bool> DeleteShapeAsync(string shapeId);
        Task<bool> UpdateShapeAsync(DrawableShape shape);
    }
}
