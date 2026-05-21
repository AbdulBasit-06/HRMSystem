using HRM.Application.DTOs;

namespace HRM.Application.Interfaces.Services
{
    public interface IAuditService
    {
        Task LogAsync(string action, string entityName, int entityId, string? oldValue, string? newValue, int? userId);
        Task<List<AuditLogDto>> GetLogsAsync();
    }
}