using HRM.Application.DTOs;

namespace HRM.Application.Interfaces.Services
{
    public interface IAttendanceService
    {
        Task MarkCheckInAsync(int empId);
        Task MarkCheckOutAsync(int empId);

        Task<List<AttendanceDto>> GetByEmployeeAsync(int empId);
        Task<List<AttendanceDto>> GetByDateRangeAsync(DateTime from, DateTime to);
    }
}