namespace HRM.Domain.Entities
{
    public class LeaveType
    {
        public int LeaveTypeId { get; set; }
        public string Name { get; set; } = null!;
        public int TotalAllowedPerYear { get; set; }
        public bool IsPaid { get; set; }
        public bool CarryForwardAllowed { get; set; }

        public ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();
    }
}