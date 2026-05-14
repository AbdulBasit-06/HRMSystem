using HRM.Application.DTOs;
public interface ILeaveTypeService
{
    Task<List<LeaveTypeDto>> GetAllAsync();
    Task<int> CreateAsync(LeaveTypeDto dto);
}