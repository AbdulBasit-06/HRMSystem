using HRM.Application.DTOs;

public interface IDesignationService
{
    Task<List<DesignationDto>> GetAllAsync();
    Task<int> CreateAsync(string name);
}