using HRM.Application.DTOs;

namespace HRM.Application.Interfaces.Services
{
    public interface IDepartmentService
    {
        Task<List<DepartmentDto>> GetAllAsync();

        Task<DepartmentDto?> GetByIdAsync(int id);

        Task<int> CreateAsync(CreateDepartmentDto dto);

        Task UpdateAsync(UpdateDepartmentDto dto);

        Task DeleteAsync(int id);
    }
}