using System.Collections.Generic;
using System.Threading.Tasks;

namespace BTCN.Services.Statistics
{
    /// <summary>
    /// Statistics data model for shape usage
    /// </summary>
    public class ShapeStatistics
    {
        public string ShapeType { get; set; } = string.Empty;
        public int Count { get; set; }
        public double Percentage { get; set; }
    }

    /// <summary>
    /// Statistics data model for template usage
    /// </summary>
    public class TemplateStatistics
    {
        public int TemplateId { get; set; }
        public string TemplateName { get; set; } = string.Empty;
        public int UsageCount { get; set; }
    }

    /// <summary>
    /// Service interface for statistics and analytics
    /// </summary>
    public interface IStatisticsService
    {
        Task<List<ShapeStatistics>> GetShapeTypeStatisticsAsync(int profileId);
        Task<List<TemplateStatistics>> GetPopularTemplatesStatisticsAsync(int profileId, int count = 5);
        Task<int> GetTotalCanvasCountAsync(int profileId);
        Task<int> GetTotalShapeCountAsync(int profileId);
        Task<int> GetTotalTemplateCountAsync(int profileId);
        Task<Dictionary<string, int>> GetShapeCountByCanvasAsync(int profileId);
    }
}
