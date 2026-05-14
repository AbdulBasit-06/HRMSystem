using System.ComponentModel.DataAnnotations;

namespace HRM.Domain.Entities;

public class Salary
{
    [Key]
    public int SalaryId { get; set; }

    public int EmpId { get; set; }
    public Employee Employee { get; set; } = null!;

    public decimal BasicSalary { get; set; }

    public int Month { get; set; }
    public int Year { get; set; }

    public decimal NetSalary { get; set; }

    public DateTime CreatedAt { get; set; }
}