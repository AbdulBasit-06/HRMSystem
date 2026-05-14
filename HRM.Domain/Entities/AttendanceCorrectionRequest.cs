using System.ComponentModel.DataAnnotations;

namespace HRM.Domain.Entities
{
    public class AttendanceCorrectionRequest
    {
        [Key]
        public int RequestId { get; set; }

        public int EmpId { get; set; }
        public Employee Employee { get; set; } = null!;

        public int AttendanceId { get; set; }
        public Attendance Attendance { get; set; } = null!;

        public TimeSpan? RequestedCheckIn { get; set; }
        public TimeSpan? RequestedCheckOut { get; set; }

        public string Reason { get; set; } = null!;

        public string Status { get; set; } = "Pending";

        public int? ReviewedBy { get; set; }
        public DateTime? ReviewedAt { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}