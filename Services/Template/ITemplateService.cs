using BTCN.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using TemplateModel = BTCN.Models.Template;

namespace BTCN.Services.Template
{
    /// <summary>
    /// Service interface for managing shape templates
    /// </summary>
    public interface ITemplateService
    {
        Task<List<TemplateModel>> GetAllTemplatesAsync(int profileId);
        Task<TemplateModel?> GetTemplateByIdAsync(int id);
        Task<TemplateModel?> CreateTemplateAsync(TemplateModel template);
        Task<bool> UpdateTemplateAsync(TemplateModel template);
        Task<bool> DeleteTemplateAsync(int id);
        Task<List<TemplateModel>> GetPopularTemplatesAsync(int profileId, int count = 5);
        Task<bool> IncrementUsageCountAsync(int templateId);
        Task<TemplateModel?> SaveShapeAsTemplateAsync(Shape shape, string templateName, string description, int profileId);
        Task<bool> AddShapeToCanvasFromTemplateAsync(int templateId, int canvasId);
    }
}
