using HRM.Application.DTOs;

namespace HRM.Application.Interfaces.Services
{
    public interface ISalaryService
    {
        Task GenerateSalaryAsync(int empId, int month, int year);
        Task<List<SalaryDto>> GetByEmployeeAsync(int empId);
    }
}