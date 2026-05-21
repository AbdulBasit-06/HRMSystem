namespace HRM.Application.DTOs
{
    public class RoleDto
    {
        public int RoleId { get; set; }

        public string Name { get; set; } = null!;
    }

    public class CreateRoleDto
    {
        public string Name { get; set; } = null!;
    }

    public class UpdateRoleDto
    {
        public int RoleId { get; set; }

        public string Name { get; set; } = null!;
    }
}