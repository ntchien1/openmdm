using EntityFramework.Core.Repositories;
using Microsoft.AspNetCore.SignalR;

namespace OpenMDM_API.Services
{
    public class MdmHub : Hub
    {
        private readonly ICacheRepository _cacheRepo;

        public MdmHub(ICacheRepository cacheRepo)
        {
            _cacheRepo = cacheRepo;
        }

        /// <summary>
        /// Kích hoạt khi ứng dụng MDM Android kết nối thành công vào Websocket
        /// </summary>
        public override async Task OnConnectedAsync()
        {
            // App Android bắt buộc phải truyền EmployeeId lên qua Query String (Ví dụ: /mdmhub?employeeId=EMP1001)
            var employeeId = Context.GetHttpContext()?.Request.Query["employeeId"].ToString();

            if (!string.IsNullOrEmpty(employeeId))
            {
                // 1. Thêm ConnectionId mới vào Tập hợp (Redis Set) của riêng nhân viên này
                await _cacheRepo.AddWebsocketConnectionAsync(employeeId, Context.ConnectionId);

                // 2. Lưu ánh xạ ngược ConnectionId -> EmployeeId phục vụ việc dọn dẹp khi mất mạng ngầm (Hết hạn sau 24h)
                await _cacheRepo.SetConnectionMappingAsync(Context.ConnectionId, employeeId, TimeSpan.FromHours(24));

                Console.WriteLine($"[WEBSOCKET] Thiết bị {Context.ConnectionId} của Nhân viên {employeeId} đã ONLINE.");
            }
            else
            {
                // Từ chối kết nối nếu không truyền mã nhân viên lên để bảo mật
                Context.Abort();
            }

            await base.OnConnectedAsync();
        }

        /// <summary>
        /// Kích hoạt khi ứng dụng MDM Android bị ngắt kết nối (Tắt mạng, tắt app, hoặc sập nguồn)
        /// </summary>
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            // Tìm xem ConnectionId vừa ngắt kết nối này là thuộc về nhân viên nào
            var employeeId = await _cacheRepo.GetEmployeeIdByConnectionAsync(Context.ConnectionId);

            if (!string.IsNullOrEmpty(employeeId))
            {
                // 1. Xóa ConnectionId cụ thể này ra khỏi tập hợp Redis Set của nhân viên (Hàm có sẵn cơ chế an toàn)
                await _cacheRepo.DeleteWebsocketConnectionAsync(employeeId, Context.ConnectionId);

                // 2. Xóa luôn bản ghi ánh xạ ngược
                await _cacheRepo.DeleteConnectionMappingAsync(Context.ConnectionId);

                Console.WriteLine($"[WEBSOCKET] Thiết bị {Context.ConnectionId} của Nhân viên {employeeId} đã OFFLINE. Lý do lỗi: {exception?.Message ?? "Ngắt kết nối chủ động"}");
            }

            await base.OnDisconnectedAsync(exception);
        }
    }
}
