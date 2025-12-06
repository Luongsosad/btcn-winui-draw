using BTCN.Models;
using BTCN.Services.Database;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TemplateModel = BTCN.Models.Template;

namespace BTCN.Services.Template
{
    /// <summary>
    /// Service implementation for managing shape templates
    /// </summary>
    public class TemplateService : ITemplateService
    {
        private readonly AppDbContext _context;

        public TemplateService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<TemplateModel>> GetAllTemplatesAsync(int profileId)
        {
            try
            {
                return await _context.Templates
                    .Include(t => t.Shapes)
                    .Where(t => t.ProfileId == profileId)
                    .OrderByDescending(t => t.CreatedAt)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting templates: {ex.Message}");
                return new List<TemplateModel>();
            }
        }

        public async Task<TemplateModel?> GetTemplateByIdAsync(int id)
        {
            try
            {
                return await _context.Templates
                    .Include(t => t.Shapes)
                    .FirstOrDefaultAsync(t => t.Id == id);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting template: {ex.Message}");
                return null;
            }
        }

        public async Task<TemplateModel?> CreateTemplateAsync(TemplateModel template)
        {
            try
            {
                template.CreatedAt = DateTime.Now;
                template.UsageCount = 0;

                _context.Templates.Add(template);
                await _context.SaveChangesAsync();

                return template;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error creating template: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> UpdateTemplateAsync(TemplateModel template)
        {
            try
            {
                _context.Templates.Update(template);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating template: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteTemplateAsync(int id)
        {
            try
            {
                var template = await _context.Templates.FindAsync(id);
                if (template == null) return false;

                _context.Templates.Remove(template);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error deleting template: {ex.Message}");
                return false;
            }
        }

        public async Task<List<TemplateModel>> GetPopularTemplatesAsync(int profileId, int count = 5)
        {
            try
            {
                return await _context.Templates
                    .Include(t => t.Shapes)
                    .Where(t => t.ProfileId == profileId)
                    .OrderByDescending(t => t.UsageCount)
                    .Take(count)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting popular templates: {ex.Message}");
                return new List<TemplateModel>();
            }
        }

        public async Task<bool> IncrementUsageCountAsync(int templateId)
        {
            try
            {
                var template = await _context.Templates.FindAsync(templateId);
                if (template == null) return false;

                template.UsageCount++;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error incrementing usage count: {ex.Message}");
                return false;
            }
        }

        public async Task<TemplateModel?> SaveShapeAsTemplateAsync(Shape shape, string templateName, string description, int profileId)
        {
            try
            {
                var template = new TemplateModel
                {
                    Name = templateName,
                    Description = description,
                    ProfileId = profileId,
                    CreatedAt = DateTime.Now,
                    UsageCount = 0
                };

                _context.Templates.Add(template);
                await _context.SaveChangesAsync();

                var templateShape = new Shape
                {
                    Type = shape.Type,
                    GeometryData = shape.GeometryData,
                    StrokeColor = shape.StrokeColor,
                    StrokeThickness = shape.StrokeThickness,
                    StrokeStyle = shape.StrokeStyle,
                    FillColor = shape.FillColor,
                    TemplateId = template.Id,
                    CreatedAt = DateTime.Now
                };

                _context.Shapes.Add(templateShape);
                await _context.SaveChangesAsync();

                return await GetTemplateByIdAsync(template.Id);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving shape as template: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> AddShapeToCanvasFromTemplateAsync(int templateId, int canvasId)
        {
            try
            {
                var template = await GetTemplateByIdAsync(templateId);
                if (template == null || template.Shapes == null || !template.Shapes.Any())
                    return false;

                foreach (var templateShape in template.Shapes)
                {
                    var newShape = new Shape
                    {
                        Type = templateShape.Type,
                        GeometryData = templateShape.GeometryData,
                        StrokeColor = templateShape.StrokeColor,
                        StrokeThickness = templateShape.StrokeThickness,
                        StrokeStyle = templateShape.StrokeStyle,
                        FillColor = templateShape.FillColor,
                        CanvasId = canvasId,
                        CreatedAt = DateTime.Now
                    };

                    _context.Shapes.Add(newShape);
                }

                await _context.SaveChangesAsync();
                await IncrementUsageCountAsync(templateId);

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error adding shape from template: {ex.Message}");
                return false;
            }
        }
    }
}
