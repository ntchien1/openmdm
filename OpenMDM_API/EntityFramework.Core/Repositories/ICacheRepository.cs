using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFramework.Core.Repositories
{
    public interface ICacheRepository
    {
        // 1. Quản lý trạng thái IN/OUT (Giữ nguyên)
        Task<bool> SetUserStatusAsync(string employeeId, string status, TimeSpan? expiry = null, CancellationToken cancellationToken = default);
        Task<string?> GetUserStatusAsync(string employeeId, CancellationToken cancellationToken = default);

        // 2. CẢI TIẾN: Quản lý tập hợp kết nối Websocket Client (Dùng Redis Set)
        Task<bool> AddWebsocketConnectionAsync(string employeeId, string connectionId, CancellationToken cancellationToken = default);
        Task<IEnumerable<string>> GetUserWebsocketConnectionsAsync(string employeeId, CancellationToken cancellationToken = default);
        Task<bool> DeleteWebsocketConnectionAsync(string employeeId, string connectionId, CancellationToken cancellationToken = default);

        // 3. Quản lý ánh xạ ngược ConnectionId -> EmployeeId (Giữ nguyên để Reconnect)
        Task<bool> SetConnectionMappingAsync(string connectionId, string employeeId, TimeSpan expiry, CancellationToken cancellationToken = default);
        Task<string?> GetEmployeeIdByConnectionAsync(string connectionId, CancellationToken cancellationToken = default);
        Task<bool> DeleteConnectionMappingAsync(string connectionId, CancellationToken cancellationToken = default);
    }
}
