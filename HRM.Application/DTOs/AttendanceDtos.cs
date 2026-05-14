namespace HRM.Application.DTOs
{
    #region ATTENDANCE

    public class AttendanceDto
    {
        public int AttendanceId { get; set; }

        public string EmployeeName { get; set; } = null!;

        public DateTime AttendanceDate { get; set; }

        public TimeSpan? CheckIn { get; set; }
        public TimeSpan? CheckOut { get; set; }

        public string Source { get; set; } = null!;

        public string Status { get; set; } = null!;
    }

    #endregion


    #region MARK ATTENDANCE (INPUT)

    public class MarkAttendanceDto
    {
        public int EmpId { get; set; }

        public DateTime AttendanceDate { get; set; }

        public TimeSpan? CheckIn { get; set; }
        public TimeSpan? CheckOut { get; set; }
    }

    #endregion


    #region ATTENDANCE CORRECTION REQUEST

    public class AttendanceCorrectionRequestDto
    {
        public int RequestId { get; set; }

        public int AttendanceId { get; set; }

        public string EmployeeName { get; set; } = null!;

        public TimeSpan? RequestedCheckIn { get; set; }
        public TimeSpan? RequestedCheckOut { get; set; }

        public string Reason { get; set; } = null!;

        public string Status { get; set; } = null!;

        public DateTime CreatedAt { get; set; }
    }

    #endregion


    #region CREATE CORRECTION REQUEST

    public class CreateAttendanceCorrectionRequestDto
    {
        public int EmpId { get; set; }
        public int AttendanceId { get; set; }

        public TimeSpan? RequestedCheckIn { get; set; }
        public TimeSpan? RequestedCheckOut { get; set; }

        public string Reason { get; set; } = null!;
    }

    #endregion


    #region REVIEW CORRECTION REQUEST

    public class ReviewAttendanceCorrectionDto
    {
        public int RequestId { get; set; }

        public bool IsApproved { get; set; }

        public string? RejectionReason { get; set; }
    }

    #endregion
}