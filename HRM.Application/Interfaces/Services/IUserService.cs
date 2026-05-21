using HRM.Application.DTOs;

namespace HRM.Application.Interfaces.Services
{
    public interface IUserService
    {
        Task<List<UserDto>> GetAllAsync();
        Task<UserDto> GetByIdAsync(int id);
        Task ActivateUserAsync(int userId);
        Task DeactivateUserAsync(int userId);
    }
}
