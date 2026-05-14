namespace HRM.Application.DTOs
{
    #region LEAVE TYPE

    public class LeaveTypeDto
    {
        public int LeaveTypeId { get; set; }
        public string Name { get; set; } = null!;
        public int TotalAllowedPerYear { get; set; }
        public bool IsPaid { get; set; }
        public bool CarryForwardAllowed { get; set; }
    }

    #endregion


    #region LEAVE REQUEST

    public class LeaveRequestDto
    {
        public int LeaveId { get; set; }

        public string EmployeeName { get; set; } = null!;
        public string LeaveTypeName { get; set; } = null!;

        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        public int TotalDays { get; set; }

        public string? Reason { get; set; }

        public string Status { get; set; } = null!;

        public DateTime AppliedAt { get; set; }
        public DateTime? ApprovedAt { get; set; }
    }

    #endregion


    #region CREATE LEAVE REQUEST

    public class CreateLeaveRequestDto
    {
        public int EmpId { get; set; }
        public int LeaveTypeId { get; set; }

        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        public string? Reason { get; set; }
    }

    #endregion


    #region APPROVE / REJECT LEAVE

    public class ReviewLeaveRequestDto
    {
        public int LeaveId { get; set; }

        public bool IsApproved { get; set; }

        public string? RejectionReason { get; set; }
    }

    #endregion


    #region LEAVE BALANCE

    public class EmployeeLeaveBalanceDto
    {
        public int EmpId { get; set; }

        public string EmployeeName { get; set; } = null!;
        public string LeaveTypeName { get; set; } = null!;

        public int Year { get; set; }

        public int TotalAllowed { get; set; }
        public int UsedLeaves { get; set; }
        public int RemainingLeaves { get; set; }
    }

    #endregion
}