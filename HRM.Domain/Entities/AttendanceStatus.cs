using System.ComponentModel.DataAnnotations;

namespace HRM.Domain.Entities;

public class AttendanceStatus
{
    [Key]
    public int StatusId { get; set; }

    public string Name { get; set; } = null!;
}