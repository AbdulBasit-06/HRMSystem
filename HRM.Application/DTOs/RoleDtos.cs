namespace HRM.Application.DTOs
{
    // =========================
    // ROLE (READ)
    // =========================
    public class RoleDto
    {
        public int RoleId { get; set; }

        public string Name { get; set; } = null!;
    }

    // =========================
    // CREATE ROLE
    // =========================
    public class CreateRoleDto
    {
        public string Name { get; set; } = null!;
    }

    // =========================
    // UPDATE ROLE
    // =========================
    public class UpdateRoleDto
    {
        public int RoleId { get; set; }

        public string Name { get; set; } = null!;
    }
}