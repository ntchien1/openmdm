using EntityFramework.Core.Entity;

namespace EntityFramework.Core.Repositories
{
    public class UserStatusRepository : GenericRepository<UserStatus>, IUserStatusRepository
    {
        public UserStatusRepository(MdmDbContext context) : base(context)
        {
        }

        public async Task UpsertStatusAsync(string employeeId, string fullName, string status, CancellationToken cancellationToken = default)
        {
            var userStatus = await _dbSet.FindAsync(new object?[] { employeeId }, cancellationToken);
            if (userStatus == null)
            {
                await _dbSet.AddAsync(new UserStatus
                {
                    EmployeeId = employeeId,
                    FullName = fullName,
                    CurrentStatus = status,
                    UpdatedAt = DateTime.UtcNow
                }, cancellationToken);
            }
            else
            {
                userStatus.FullName = fullName;
                userStatus.CurrentStatus = status;
                userStatus.UpdatedAt = DateTime.UtcNow;
            }
        }
    }
}
