using HRM.Domain.Entities;

namespace HRM.Application.Interfaces.Services {
    public interface IAttendanceCorrectionService
    {
        Task RequestCorrectionAsync(AttendanceCorrectionRequest dto);
        Task ApproveAsync(int requestId, int reviewedBy);
        Task RejectAsync(int requestId, int reviewedBy, string reason);
    }
}
