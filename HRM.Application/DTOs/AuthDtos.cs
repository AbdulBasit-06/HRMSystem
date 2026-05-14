namespace HRM.Application.DTOs
{
    // =========================
    // LOGIN
    // =========================
    public class LoginDto
    {
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
    }

    // =========================
    // REGISTER USER
    // =========================
    public class RegisterUserDto
    {
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
    }

    // =========================
    // AUTH RESPONSE (JWT OUTPUT)
    // =========================
    public class AuthResponseDto
    {
        public int UserId { get; set; }
        public string Username { get; set; } = null!;

        public string Token { get; set; } = null!;

        public List<string> Roles { get; set; } = new();
    }

    // =========================
    // USER INFO (ADMIN PANEL / PROFILE)
    // =========================
    public class UserDto
    {
        public int UserId { get; set; }

        public string Username { get; set; } = null!;

        public bool IsActive { get; set; }

        public List<string> Roles { get; set; } = new();
    }

    // =========================
    // ASSIGN ROLE TO USER
    // =========================
    public class AssignRoleDto
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
    }
}