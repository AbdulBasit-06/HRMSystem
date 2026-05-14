using HRM.Application.DTOs;

public interface IEmployeeLeaveService
{
    Task<EmployeeLeaveBalanceDto> GetBalanceAsync(int empId, int year);
    Task UpdateBalanceAsync(int empId, int leaveTypeId, int usedLeaves);
}