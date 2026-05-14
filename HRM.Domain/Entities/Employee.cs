using System.ComponentModel.DataAnnotations;

namespace HRM.Domain.Entities;

public class Employee
{
    [Key]
    public int EmpId { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public string FullName { get; set; } = null!;
    public string? Email { get; set; }
    public string? Phone { get; set; }

    public int DepartmentId { get; set; }
    public Department Department { get; set; } = null!;

    public int DesignationId { get; set; }
    public Designation Designation { get; set; } = null!;

    public int StatusId { get; set; }
    public EmployeeStatus Status { get; set; } = null!;

    public DateTime JoinDate { get; set; }
}