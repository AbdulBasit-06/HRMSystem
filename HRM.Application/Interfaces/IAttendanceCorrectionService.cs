using HRM.Domain.Entities;

public interface IAttendanceCorrectionService
{
    Task RequestCorrectionAsync(AttendanceCorrectionRequest dto);
    Task ApproveAsync(int requestId, int reviewedBy);
    Task RejectAsync(int requestId, int reviewedBy, string reason);
}