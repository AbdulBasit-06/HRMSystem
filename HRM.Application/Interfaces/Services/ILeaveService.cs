using HRM.Application.DTOs;

namespace HRM.Application.Interfaces.Services
{
    public interface ILeaveService
    {
        Task ApplyLeaveAsync(LeaveRequestDto dto);

        Task ApproveLeaveAsync(int leaveId, int approvedBy);
        Task RejectLeaveAsync(int leaveId, int approvedBy, string reason);

        Task<List<LeaveRequestDto>> GetByEmployeeAsync(int empId);
    }
}