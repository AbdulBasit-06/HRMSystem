using HRM.Application.DTOs;

namespace HRM.Application.Interfaces.Services
{
    public interface IEmployeeLeaveService
    {
        Task<EmployeeLeaveBalanceDto> GetBalanceAsync(int empId, int year);
        Task UpdateBalanceAsync(int empId, int leaveTypeId, int usedLeaves);
    }
}