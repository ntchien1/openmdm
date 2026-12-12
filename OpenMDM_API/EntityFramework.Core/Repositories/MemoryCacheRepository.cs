using Microsoft.Extensions.Caching.Memory;
using StackExchange.Redis;
using System.Net.NetworkInformation;

namespace EntityFramework.Core.Repositories
{
    public class MemoryCacheRepository : ICacheRepository
    {
        private readonly MemoryCache _cache = new MemoryCache(new MemoryCacheOptions());
        // Khóa cơ sở cho cấu trúc Set của từng user
        private const string UserSetKeyPrefix = "mdm:socket:user:";


        // --- 1. QUẢN LÝ TRẠNG THÁI IN/OUT ---
        public async Task<bool> SetUserStatusAsync(string employeeId, string status, TimeSpan? expiry = null, CancellationToken cancellationToken = default)
        {
            await Task.Yield(); // Đảm bảo phương thức này là async
            cancellationToken.ThrowIfCancellationRequested();            
            string sReturn = String.Empty;
            string key = $"user:status:{employeeId}";
            if (expiry.HasValue)
            {
                DateTimeOffset date = DateTimeOffset.Now.Add(expiry.Value);
                sReturn = _cache.Set(key, status, date);
            }
            else
                sReturn = _cache.Set(key, status);
            return (!String.IsNullOrEmpty(sReturn));
        }

        public async Task<string?> GetUserStatusAsync(string employeeId, CancellationToken cancellationToken = default)
        {
            await Task.Yield(); // Đảm bảo phương thức này là async
            cancellationToken.ThrowIfCancellationRequested();
            string key = $"user:status:{employeeId}";
            var value = _cache.Get<string>(key);
            return value;
        }

        // --- 2. CẢI TIẾN: QUẢN LÝ TẬP HỢP KẾT NỐI (REDIS SET) ---
        public async Task<bool> AddWebsocketConnectionAsync(string employeeId, string connectionId, CancellationToken cancellationToken = default)
        {
            await Task.Yield(); // Đảm bảo phương thức này là async
            cancellationToken.ThrowIfCancellationRequested();
            string key = $"{UserSetKeyPrefix}{employeeId}";
            var value = _cache.Get<IList<string>>(key);
            if (value == null)
            {
                value = new List<string>();
                value.Add(connectionId);
            }
            var v1 = _cache.Set<IList<string>>(key, value);
            return (v1 != null);
        }

        public async Task<IEnumerable<string>> GetUserWebsocketConnectionsAsync(string employeeId, CancellationToken cancellationToken = default)
        {
            await Task.Yield(); // Đảm bảo phương thức này là async
            cancellationToken.ThrowIfCancellationRequested();
            string key = $"{UserSetKeyPrefix}{employeeId}";
            // SMEMBERS: Lấy ra toàn bộ Connection ID đang online của nhân viên này
            var members = _cache.Get<IList<string>>(key);
            return members?.Select(m => m.ToString()) ?? Enumerable.Empty<string>();
        }

        public async Task<bool> DeleteWebsocketConnectionAsync(string employeeId, string connectionId, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            string key = $"{UserSetKeyPrefix}{employeeId}";
            var value = _cache.Get<IList<string>>(key);

            // SREM: Xóa bỏ duy nhất Connection ID bị ngắt kết nối (hoặc bị Zombie) ra khỏi tập hợp
            if (value != null)
            {
                foreach(var item in value.ToList())
                {
                    if (item == connectionId)
                    {
                        value.Remove(item);
                        break;
                    }
                }
            }
            if (value == null || value.Count == 0)
            {
                _cache.Remove(key);
                return true;
            }
            else
            {
                var v1 = _cache.Set<IList<string>>(key, value);
                return (v1 != null);
            }           
        }

        // --- 3. QUẢN LÝ ÁNH XẠ NGƯỢC ---
        public async Task<bool> SetConnectionMappingAsync(string connectionId, string employeeId, TimeSpan expiry, CancellationToken cancellationToken = default)
        {
            await Task.Yield(); // Đảm bảo phương thức này là async
            cancellationToken.ThrowIfCancellationRequested();
            string sReturn = String.Empty;
            string key = $"conn:{connectionId}";
            DateTimeOffset date = DateTimeOffset.Now.Add(expiry);
            sReturn = _cache.Set(key, employeeId, date);
            return (!String.IsNullOrEmpty(sReturn));
        }

        public async Task<string?> GetEmployeeIdByConnectionAsync(string connectionId, CancellationToken cancellationToken = default)
        {
            await Task.Yield(); // Đảm bảo phương thức này là async
            cancellationToken.ThrowIfCancellationRequested();
            string sReturn = String.Empty;
            string key = $"conn:{connectionId}";

            var value = _cache.Get<string>(key);
            return value;
        }

        public async Task<bool> DeleteConnectionMappingAsync(string connectionId, CancellationToken cancellationToken = default)
        {
            await Task.Yield(); // Đảm bảo phương thức này là async
            cancellationToken.ThrowIfCancellationRequested();
            string sReturn = String.Empty;
            string key = $"conn:{connectionId}";

            var value = _cache.Get<string>(key);
            _cache.Remove(key);
            return value != null;
        }
    }
}
