using Microsoft.EntityFrameworkCore;
using EntityFramework.Core.Entity;

namespace EntityFramework.Core.Repositories
{
    public class AttendanceLogRepository : GenericRepository<AttendanceLog>, IAttendanceLogRepository
    {
        public AttendanceLogRepository(MdmDbContext context) : base(context)
        {
        }

        public async Task<AttendanceLog?> GetLatestLogAsync(string employeeId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(l => l.EmployeeId == employeeId)
                .OrderByDescending(l => l.Timestamp)
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
