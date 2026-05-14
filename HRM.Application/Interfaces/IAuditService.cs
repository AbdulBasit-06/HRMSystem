using HRM.Application.DTOs;

public interface IAuditService
{
    Task LogAsync(string action, string entityName, int entityId, string? oldValue, string? newValue, int? userId);
    Task<List<AuditLogDto>> GetLogsAsync();
}