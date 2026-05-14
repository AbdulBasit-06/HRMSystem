using System.ComponentModel.DataAnnotations;

namespace HRM.Domain.Entities;

public class EmployeeLeaveBalance
{
    [Key]
    public int Id { get; set; }

    public int EmpId { get; set; }
    public Employee Employee { get; set; } = null!;

    public int LeaveTypeId { get; set; }
    public LeaveType LeaveType { get; set; } = null!;

    public int Year { get; set; }
    public int TotalAllowed { get; set; }
    public int UsedLeaves { get; set; }
    public int RemainingLeaves { get; set; }
}