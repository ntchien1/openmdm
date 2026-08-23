using EntityFramework.Core.Entity;
using Microsoft.EntityFrameworkCore;

namespace EntityFramework.Core.Repositories
{
    public class MdmDeviceRepository : GenericRepository<MdmDevice>, IMdmDeviceRepository
    {
        public MdmDeviceRepository(MdmDbContext context) : base(context)
        {
        }

        public async Task<MdmDevice?> GetByDeviceIdAsync(string deviceId, CancellationToken cancellationToken = default)
        {
            return await _dbSet.FirstOrDefaultAsync(d => d.DeviceId == deviceId, cancellationToken);
        }

        public async Task<IEnumerable<string>> GetActiveDeviceTokensAsync(string employeeId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(d => d.EmployeeId == employeeId && d.IsActive)
                .Select(d => d.DeviceId)
                .ToListAsync(cancellationToken);
        }
    }
}
