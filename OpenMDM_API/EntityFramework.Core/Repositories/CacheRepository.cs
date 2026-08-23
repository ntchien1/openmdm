using StackExchange.Redis;

namespace EntityFramework.Core.Repositories
{
    public class CacheRepository : ICacheRepository
    {
        private readonly IDatabase _redisDb;
        // Khóa cơ sở cho cấu trúc Set của từng user
        private const string UserSetKeyPrefix = "mdm:socket:user:";

        public CacheRepository(IConnectionMultiplexer redis)
        {
            _redisDb = redis.GetDatabase();
        }

        // --- 1. QUẢN LÝ TRẠNG THÁI IN/OUT ---
        public async Task<bool> SetUserStatusAsync(string employeeId, string status, TimeSpan? expiry = null, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return await _redisDb.StringSetAsync($"user:status:{employeeId}", status, expiry);
        }

        public async Task<string?> GetUserStatusAsync(string employeeId, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var value = await _redisDb.StringGetAsync($"user:status:{employeeId}");
            return value.HasValue ? value.ToString() : null;
        }

        // --- 2. CẢI TIẾN: QUẢN LÝ TẬP HỢP KẾT NỐI (REDIS SET) ---
        public async Task<bool> AddWebsocketConnectionAsync(string employeeId, string connectionId, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            string key = $"{UserSetKeyPrefix}{employeeId}";
            // SADD: Thêm ConnectionId vào tập hợp của nhân viên này, tự động bỏ qua nếu trùng
            return await _redisDb.SetAddAsync(key, connectionId);
        }

        public async Task<IEnumerable<string>> GetUserWebsocketConnectionsAsync(string employeeId, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            string key = $"{UserSetKeyPrefix}{employeeId}";
            // SMEMBERS: Lấy ra toàn bộ Connection ID đang online của nhân viên này
            var members = await _redisDb.SetMembersAsync(key);
            return members.Select(m => m.ToString());
        }

        public async Task<bool> DeleteWebsocketConnectionAsync(string employeeId, string connectionId, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            string key = $"{UserSetKeyPrefix}{employeeId}";
            // SREM: Xóa bỏ duy nhất Connection ID bị ngắt kết nối (hoặc bị Zombie) ra khỏi tập hợp
            return await _redisDb.SetRemoveAsync(key, connectionId);
        }

        // --- 3. QUẢN LÝ ÁNH XẠ NGƯỢC ---
        public async Task<bool> SetConnectionMappingAsync(string connectionId, string employeeId, TimeSpan expiry, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return await _redisDb.StringSetAsync($"conn:{connectionId}", employeeId, expiry);
        }

        public async Task<string?> GetEmployeeIdByConnectionAsync(string connectionId, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var value = await _redisDb.StringGetAsync($"conn:{connectionId}");
            return value.HasValue ? value.ToString() : null;
        }

        public async Task<bool> DeleteConnectionMappingAsync(string connectionId, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return await _redisDb.KeyDeleteAsync($"conn:{connectionId}");
        }
    }
}
