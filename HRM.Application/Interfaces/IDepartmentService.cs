using HRM.Application.DTOs;

public interface IDepartmentService
{
    Task<List<DepartmentDto>> GetAllAsync();
    Task<int> CreateAsync(string name);
}