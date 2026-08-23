using EntityFramework.Core.Entity;

namespace EntityFramework.Core.Repositories
{
    public interface IMdmDeviceRepository : IGenericRepository<MdmDevice>
    {
        // Hàm đặc thù: Tìm thiết bị dựa vào Token duy nhất cấp bởi Firebase
        Task<MdmDevice?> GetByDeviceIdAsync(string deviceId, CancellationToken cancellationToken = default);

        // Hàm đặc thù: Lấy danh sách tất cả các thiết bị đang hoạt động của 1 nhân viên để bắn FCM
        Task<IEnumerable<string>> GetActiveDeviceTokensAsync(string employeeId, CancellationToken cancellationToken = default);
    }
}
