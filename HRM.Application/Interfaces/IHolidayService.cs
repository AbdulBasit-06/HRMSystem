using HRM.Application.DTOs;

public interface IHolidayService
{
    Task<List<HolidayDto>> GetAllAsync();
    Task<bool> IsHolidayAsync(DateTime date);
}