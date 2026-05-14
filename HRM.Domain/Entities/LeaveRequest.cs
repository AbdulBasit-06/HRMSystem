using System.ComponentModel.DataAnnotations;

namespace HRM.Domain.Entities;

public class LeaveRequest
{
    [Key]
    public int LeaveId { get; set; }

    public int EmpId { get; set; }
    public Employee Employee { get; set; } = null!;

    public int LeaveTypeId { get; set; }
    public LeaveType LeaveType { get; set; } = null!;

    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }

    public int TotalDays { get; set; }

    public string Reason { get; set; } = null!;
    public string Status { get; set; } = "Pending";

    public int? ApprovedBy { get; set; }

    public DateTime AppliedAt { get; set; }
    public DateTime? ApprovedAt { get; set; }
}