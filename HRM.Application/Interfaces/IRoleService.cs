using HRM.Application.DTOs;
public interface IRoleService
{
    Task<List<RoleDto>> GetAllAsync();
    Task AssignRoleAsync(int userId, int roleId);
    Task RemoveRoleAsync(int userId, int roleId);
}