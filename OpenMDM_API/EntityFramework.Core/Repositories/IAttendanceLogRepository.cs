using EntityFramework.Core.Entity;

namespace EntityFramework.Core.Repositories
{
    public interface IAttendanceLogRepository : IGenericRepository<AttendanceLog>
    {
        // Hàm đặc thù: Lấy bản ghi log mới nhất của một nhân viên
        Task<AttendanceLog?> GetLatestLogAsync(string employeeId, CancellationToken cancellationToken = default);
    }
}
