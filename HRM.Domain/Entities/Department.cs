using System.ComponentModel.DataAnnotations;

namespace HRM.Domain.Entities;

public class Department
{
    [Key]
    public int DepartmentId { get; set; }

    public string Name { get; set; } = null!;
}