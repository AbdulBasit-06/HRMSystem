using System.ComponentModel.DataAnnotations;

namespace HRM.Domain.Entities;

public class User
{
    [Key]
    public int UserId { get; set; }
    public string Username { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public int RoleId { get; set; }
    public Role Role { get; set; } = null!;
}