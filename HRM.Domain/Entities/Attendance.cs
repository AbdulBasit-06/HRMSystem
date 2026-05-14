using System.ComponentModel.DataAnnotations;

namespace HRM.Domain.Entities;

public class Attendance
{
    [Key]
    public int AttendanceId { get; set; }

    public int EmpId { get; set; }
    public Employee Employee { get; set; } = null!;

    public DateTime AttendanceDate { get; set; }

    public TimeSpan? CheckIn { get; set; }
    public TimeSpan? CheckOut { get; set; }

    public string Source { get; set; } = "Manual";

    public int StatusId { get; set; }
    public AttendanceStatus Status { get; set; } = null!;
}