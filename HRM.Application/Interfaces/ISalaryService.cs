using HRM.Application.DTOs;
public interface ISalaryService
{
    Task GenerateSalaryAsync(int empId, int month, int year);
    Task<List<SalaryDto>> GetByEmployeeAsync(int empId);
}