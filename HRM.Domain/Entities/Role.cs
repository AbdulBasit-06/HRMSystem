using System.ComponentModel.DataAnnotations;

namespace HRM.Domain.Entities;

public class Role
{
    [Key]
    public int RoleId { get; set; }

    public string Name { get; set; } = null!;
}