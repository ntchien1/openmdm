using EntityFramework.Core.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFramework.Core.Repositories
{
    public interface IUserStatusRepository : IGenericRepository<UserStatus>
    {
        // Hàm đặc thù: Upsert (Cập nhật nếu có, tạo mới nếu chưa có) trạng thái và tên
        Task UpsertStatusAsync(string employeeId, string fullName, string status, CancellationToken cancellationToken = default);
    }
}
