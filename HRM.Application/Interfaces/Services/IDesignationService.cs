using HRM.Application.DTOs;

namespace HRM.Application.Interfaces.Services
{
    public interface IDesignationService
    {
        Task<List<DesignationDto>> GetAllAsync();

        Task<DesignationDto?> GetByIdAsync(int id);

        Task<int> CreateAsync(CreateDesignationDto dto);

        Task UpdateAsync(UpdateDesignationDto dto);

        Task DeleteAsync(int id);
    }
}