using HRM.Application.DTOs;

public interface IEmployeeService
{
    Task<List<EmployeeDto>> GetAllAsync();
    Task<EmployeeDto> GetByIdAsync(int id);

    Task<int> CreateAsync(CreateEmployeeDto dto);
    Task UpdateAsync(UpdateEmployeeDto dto);

    Task TerminateEmployeeAsync(int empId, string reason);
    Task ResignEmployeeAsync(int empId, string reason);
}