namespace HRM.Application.DTOs
{
    public class AuditLogDto
    {
        public int LogId { get; set; }

        public int? UserId { get; set; }
        public string? Username { get; set; }

        public string Action { get; set; } = null!;
        public string EntityName { get; set; } = null!;
        public int EntityId { get; set; }

        public string? OldValue { get; set; }
        public string? NewValue { get; set; }

        public string? Description { get; set; }

        public string? IpAddress { get; set; }

        public DateTime CreatedAt { get; set; }
    }

    public class CreateAuditLogDto
    {
        public int? UserId { get; set; }

        public string Action { get; set; } = null!;
        public string EntityName { get; set; } = null!;
        public int EntityId { get; set; }

        public string? OldValue { get; set; }
        public string? NewValue { get; set; }

        public string? Description { get; set; }

        public string? IpAddress { get; set; }
    }
}