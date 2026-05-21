using HRM.Application.DTOs;

namespace HRM.Application.Interfaces.Services
{
    public interface IRoleService
    {
        Task<List<RoleDto>> GetAllAsync();
        //Task AssignRoleAsync(int userId, int roleId);
        //Task RemoveRoleAsync(int userId, int roleId); 
        Task<RoleDto?> GetByIdAsync(int id);
        Task<int> CreateAsync(CreateRoleDto dto);
        Task UpdateAsync(UpdateRoleDto dto);
        Task DeleteAsync(int id);
    }
}