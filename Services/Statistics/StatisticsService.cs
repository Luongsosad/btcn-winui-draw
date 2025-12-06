using BTCN.Services.Database;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BTCN.Services.Statistics
{
    /// <summary>
    /// Service implementation for statistics and analytics
    /// </summary>
    public class StatisticsService : IStatisticsService
    {
        private readonly AppDbContext _context;

        public StatisticsService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ShapeStatistics>> GetShapeTypeStatisticsAsync(int profileId)
        {
            try
            {
                var shapes = await _context.Shapes
                    .Include(s => s.Canvas)
                    .Where(s => s.Canvas != null && s.Canvas.ProfileId == profileId)
                    .ToListAsync();

                var totalCount = shapes.Count;
                if (totalCount == 0)
                {
                    return new List<ShapeStatistics>();
                }

                var statistics = shapes
                    .GroupBy(s => s.Type)
                    .Select(g => new ShapeStatistics
                    {
                        ShapeType = g.Key,
                        Count = g.Count(),
                        Percentage = Math.Round((double)g.Count() / totalCount * 100, 2)
                    })
                    .OrderByDescending(s => s.Count)
                    .ToList();

                return statistics;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting shape statistics: {ex.Message}");
                return new List<ShapeStatistics>();
            }
        }

        public async Task<List<TemplateStatistics>> GetPopularTemplatesStatisticsAsync(int profileId, int count = 5)
        {
            try
            {
                var templates = await _context.Templates
                    .Where(t => t.ProfileId == profileId)
                    .OrderByDescending(t => t.UsageCount)
                    .Take(count)
                    .Select(t => new TemplateStatistics
                    {
                        TemplateId = t.Id,
                        TemplateName = t.Name,
                        UsageCount = t.UsageCount
                    })
                    .ToListAsync();

                return templates;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting template statistics: {ex.Message}");
                return new List<TemplateStatistics>();
            }
        }

        public async Task<int> GetTotalCanvasCountAsync(int profileId)
        {
            try
            {
                return await _context.Canvases
                    .Where(c => c.ProfileId == profileId)
                    .CountAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting canvas count: {ex.Message}");
                return 0;
            }
        }

        public async Task<int> GetTotalShapeCountAsync(int profileId)
        {
            try
            {
                return await _context.Shapes
                    .Include(s => s.Canvas)
                    .Where(s => s.Canvas != null && s.Canvas.ProfileId == profileId)
                    .CountAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting shape count: {ex.Message}");
                return 0;
            }
        }

        public async Task<int> GetTotalTemplateCountAsync(int profileId)
        {
            try
            {
                return await _context.Templates
                    .Where(t => t.ProfileId == profileId)
                    .CountAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting template count: {ex.Message}");
                return 0;
            }
        }

        public async Task<Dictionary<string, int>> GetShapeCountByCanvasAsync(int profileId)
        {
            try
            {
                var canvases = await _context.Canvases
                    .Include(c => c.Shapes)
                    .Where(c => c.ProfileId == profileId)
                    .ToListAsync();

                var result = canvases.ToDictionary(
                    c => c.Name,
                    c => c.Shapes?.Count ?? 0
                );

                return result;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting shape count by canvas: {ex.Message}");
                return new Dictionary<string, int>();
            }
        }
    }
}
