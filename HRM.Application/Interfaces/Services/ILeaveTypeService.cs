using HRM.Application.DTOs;

namespace HRM.Application.Interfaces.Services
{
    public interface ILeaveTypeService
    {
        Task<List<LeaveTypeDto>> GetAllAsync();
        Task<int> CreateAsync(LeaveTypeDto dto);
    }
}