namespace HRM.Domain.Entities
{
    public class EmployeeStatusHistory
    {
        public int Id { get; set; }

        public int EmpId { get; set; }
        public Employee Employee { get; set; } = null!;

        public int StatusId { get; set; }
        public EmployeeStatus Status { get; set; } = null!;

        public DateTime ActionDate { get; set; }
        public string? Reason { get; set; }

        public int? ChangedBy { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}