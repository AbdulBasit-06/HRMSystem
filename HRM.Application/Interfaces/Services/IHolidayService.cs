using HRM.Application.DTOs;

namespace HRM.Application.Interfaces.Services
{
    public interface IHolidayService
    {
        Task<List<HolidayDto>> GetAllAsync();
        Task<bool> IsHolidayAsync(DateTime date);
    }
}