using System.ComponentModel.DataAnnotations;

namespace HRM.Domain.Entities;

public class Designation
{
    [Key]
    public int DesignationId { get; set; }

    public string Name { get; set; } = null!;
}