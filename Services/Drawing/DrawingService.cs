using BTCN.Models;
using BTCN.Models.Drawing;
using BTCN.Services.Database;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BTCN.Services.Drawing
{
    /// <summary>
    /// Service for managing drawing and canvas operations
    /// </summary>
    public class DrawingService : IDrawingService
    {
        private readonly AppDbContext _context;

        public DrawingService(AppDbContext context)
        {
            _context = context;
        }

        #region Canvas Operations

        public async Task<Canvas?> CreateCanvasAsync(Canvas canvas)
        {
            try
            {
                canvas.CreatedAt = DateTime.Now;
                canvas.UpdatedAt = DateTime.Now;

                _context.Canvases.Add(canvas);
                await _context.SaveChangesAsync();

                return canvas;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error creating canvas: {ex.Message}");
                return null;
            }
        }

        public async Task<Canvas?> GetCanvasAsync(int id)
        {
            try
            {
                return await _context.Canvases
                    .Include(c => c.Shapes)
                    .FirstOrDefaultAsync(c => c.Id == id);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting canvas: {ex.Message}");
                return null;
            }
        }

        public async Task<List<Canvas>> GetCanvasesForProfileAsync(int profileId)
        {
            try
            {
                return await _context.Canvases
                    .Where(c => c.ProfileId == profileId)
                    .OrderByDescending(c => c.UpdatedAt)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting canvases: {ex.Message}");
                return new List<Canvas>();
            }
        }

        public async Task<bool> UpdateCanvasAsync(Canvas canvas)
        {
            try
            {
                var existing = await _context.Canvases.FindAsync(canvas.Id);
                if (existing == null) return false;

                existing.Name = canvas.Name;
                existing.Width = canvas.Width;
                existing.Height = canvas.Height;
                existing.BackgroundColor = canvas.BackgroundColor;
                existing.UpdatedAt = DateTime.Now;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating canvas: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteCanvasAsync(int id)
        {
            try
            {
                var canvas = await _context.Canvases.FindAsync(id);
                if (canvas == null) return false;

                _context.Canvases.Remove(canvas);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error deleting canvas: {ex.Message}");
                return false;
            }
        }

        #endregion

        #region Shape Operations

        public async Task<bool> SaveShapeAsync(int canvasId, DrawableShape shape)
        {
            try
            {
                var shapeModel = shape.ToModel();
                shapeModel.CanvasId = canvasId;

                _context.Shapes.Add(shapeModel);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving shape: {ex.Message}");
                return false;
            }
        }

        public async Task<List<DrawableShape>> GetShapesForCanvasAsync(int canvasId)
        {
            try
            {
                var shapes = await _context.Shapes
                    .Where(s => s.CanvasId == canvasId)
                    .OrderBy(s => s.CreatedAt)
                    .ToListAsync();

                var drawableShapes = new List<DrawableShape>();

                foreach (var shape in shapes)
                {
                    var drawableShape = CreateDrawableShape(shape);
                    if (drawableShape != null)
                    {
                        drawableShapes.Add(drawableShape);
                    }
                }

                return drawableShapes;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting shapes: {ex.Message}");
                return new List<DrawableShape>();
            }
        }

        public async Task<bool> DeleteShapeAsync(string shapeId)
        {
            try
            {
                var shape = await _context.Shapes.FirstOrDefaultAsync(s => s.Id.ToString() == shapeId);
                if (shape == null) return false;

                _context.Shapes.Remove(shape);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error deleting shape: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdateShapeAsync(DrawableShape shape)
        {
            try
            {
                var existing = await _context.Shapes.FirstOrDefaultAsync(s => s.Id.ToString() == shape.Id);
                if (existing == null) return false;

                existing.GeometryData = shape.GetGeometryData();
                existing.StrokeColor = shape.StrokeColor;
                existing.StrokeThickness = shape.StrokeThickness;
                existing.StrokeStyle = shape.StrokeStyle;
                existing.FillColor = shape.FillColor;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating shape: {ex.Message}");
                return false;
            }
        }

        #endregion

        #region Helper Methods

        private DrawableShape? CreateDrawableShape(Shape shapeModel)
        {
            try
            {
                DrawableShape? drawableShape = shapeModel.Type switch
                {
                    Helpers.Constants.ShapeTypes.Line => new LineShape(),
                    Helpers.Constants.ShapeTypes.Rectangle => new RectangleShape(),
                    Helpers.Constants.ShapeTypes.Circle => new CircleShape(),
                    Helpers.Constants.ShapeTypes.Oval => new OvalShape(),
                    Helpers.Constants.ShapeTypes.Triangle => new TriangleShape(),
                    Helpers.Constants.ShapeTypes.Polygon => new PolygonShape(),
                    _ => null
                };

                if (drawableShape != null)
                {
                    drawableShape.Id = shapeModel.Id.ToString();
                    drawableShape.LoadFromGeometryData(shapeModel.GeometryData);
                    drawableShape.StrokeColor = shapeModel.StrokeColor;
                    drawableShape.StrokeThickness = shapeModel.StrokeThickness;
                    drawableShape.StrokeStyle = shapeModel.StrokeStyle;
                    drawableShape.FillColor = shapeModel.FillColor;
                }

                return drawableShape;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error creating drawable shape: {ex.Message}");
                return null;
            }
        }

        #endregion
    }
}
