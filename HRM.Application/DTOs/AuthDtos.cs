namespace HRM.Application.DTOs
{
    public class LoginDto
    {
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
    }

    public class RegisterUserDto
    {
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
    }

    public class AuthResponseDto
    {
        public int UserId { get; set; }
        public string Username { get; set; } = null!;

        public string Token { get; set; } = null!;

        public List<string> Roles { get; set; } = new();
    }

    public class UserDto
    {
        public int UserId { get; set; }

        public string Username { get; set; } = null!;

        public bool IsActive { get; set; }

        public List<string> Roles { get; set; } = new();
    }

    public class AssignRoleDto
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
    }
}