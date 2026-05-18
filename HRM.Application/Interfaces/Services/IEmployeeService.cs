using HRM.Application.DTOs;

namespace HRM.Application.Interfaces.Services
{
    public interface IEmployeeService
    {
        Task<List<EmployeeDto>> GetAllAsync();

        Task<EmployeeDto?> GetByIdAsync(int id);

        Task<int> CreateAsync(CreateEmployeeDto dto);

        Task UpdateAsync(UpdateEmployeeDto dto);

        Task DeleteAsync(int id);
    }
}