using System.ComponentModel.DataAnnotations;

namespace HRM.Domain.Entities;

public class EmployeeStatus
{
    [Key]
    public int StatusId { get; set; }

    public string Name { get; set; } = null!;
}