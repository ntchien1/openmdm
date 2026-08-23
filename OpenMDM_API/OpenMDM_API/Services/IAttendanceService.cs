using OpenMDM_API.DTOs;
namespace OpenMDM_API.Services
{
    public interface IAttendanceService
    {
        Task<bool> ProcessAttendanceLogAsync(AttendanceLogDto log, CancellationToken cancellationToken = default);
    }
}
