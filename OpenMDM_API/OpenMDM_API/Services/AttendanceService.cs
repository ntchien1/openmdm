using EntityFramework.Core.Entity;
using EntityFramework.Core.Repositories;
using Microsoft.AspNetCore.SignalR;
using OpenMDM_API.DTOs;

namespace OpenMDM_API.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceLogRepository _logRepo;
        private readonly IUserStatusRepository _statusRepo;
        private readonly IMdmDeviceRepository _deviceRepo;
        private readonly ICacheRepository _cacheRepo;
        private readonly IHubContext<MdmHub> _hubContext;

        public AttendanceService(
            IAttendanceLogRepository logRepo,
            IUserStatusRepository statusRepo,
            IMdmDeviceRepository deviceRepo,
            ICacheRepository cacheRepo,
            IHubContext<MdmHub> hubContext)
        {
            _logRepo = logRepo;
            _statusRepo = statusRepo;
            _deviceRepo = deviceRepo;
            _cacheRepo = cacheRepo;
            _hubContext = hubContext;
        }

        public async Task<bool> ProcessAttendanceLogAsync(AttendanceLogDto log, CancellationToken cancellationToken = default)
        {
            // 1. Ghi nhận nhật ký thô và cập nhật bảng trạng thái Key/Value trong MariaDB
            var userStatus = await _statusRepo.GetByIdAsync(log.EmployeeId, cancellationToken);
            string employeeName = userStatus?.FullName ?? log.EmployeeName ?? "Nhân viên";

            await _statusRepo.UpsertStatusAsync(log.EmployeeId, employeeName, log.Direction, cancellationToken);

            await _logRepo.AddAsync(new AttendanceLog
            {
                EmployeeId = log.EmployeeId,
                Timestamp = DateTime.UtcNow,
                Direction = log.Direction
            }, cancellationToken);

            // Ghi đĩa vật lý: Trả về 0 tức là lỗi Database -> Dừng luồng bảo vệ
            int dbResult = await _logRepo.SaveChangesAsync(cancellationToken);
            if (dbResult == 0) return false;

            // 2. Đồng bộ trạng thái mới sang Redis Cache (Cơ chế phòng vệ Timeout 100ms)
            using (var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(100)))
            {
                try
                {
                    await _cacheRepo.SetUserStatusAsync(log.EmployeeId, log.Direction).WaitAsync(cts.Token);
                }
                catch { /* Redis lag hoặc sập -> Bỏ qua để giữ thông suốt luồng chính */ }
            }

            // 3. Đọc DANH SÁCH tất cả Connection ID đang online của nhân viên từ Redis Set (Timeout 100ms)
            IEnumerable<string> activeConnections = Enumerable.Empty<string>();
            using (var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(100)))
            {
                try
                {
                    activeConnections = await _cacheRepo.GetUserWebsocketConnectionsAsync(log.EmployeeId).WaitAsync(cts.Token);
                }
                catch { /* Redis lag -> Coi như danh sách trống để nhảy xuống nhánh Firebase */ }
            }

            // Định dạng nội dung tin nhắn cá nhân hóa theo sự kiện: LỆNH|TÊN (MÃ_SỐ)
            string command = log.Direction == "IN" ? "LOCK_CAMERA" : "UNLOCK_CAMERA";
            string messageContent = $"{command}|{employeeName} ({log.EmployeeId})";

            bool sentViaSocketAtLeastOnce = false;

            // 4. DUYỆT PHÁT LỆNH ĐỒNG THỜI CHO TẤT CẢ CÁC MÁY ĐANG ONLINE SỬ DỤNG SOCKET
            foreach (var connectionId in activeConnections)
            {
                try
                {
                    await _hubContext.Clients.Client(connectionId).SendAsync("ReceiveCommand", messageContent, cancellationToken);
                    sentViaSocketAtLeastOnce = true;
                }
                catch (Exception)
                {
                    // PHÁT HIỆN 1 THIẾT BỊ BỊ ZOMBIE -> Tách Task chạy ngầm tự dọn rác, không chặn luồng API chính
                    _ = Task.Run(async () => {
                        try
                        {
                            await _cacheRepo.DeleteWebsocketConnectionAsync(log.EmployeeId, connectionId);
                            await _cacheRepo.DeleteConnectionMappingAsync(connectionId);
                        }
                        catch { /* Bỏ qua nếu Redis sập hẳn */ }
                    });
                }
            }

            // 5. PHƯƠNG ÁN DỰ PHÒNG CUỐI CÙNG (FIREBASE PUSH NOTIFICATION)
            // Nếu nhân viên không có máy nào online hoặc TẤT CẢ các máy đang giữ kết nối ma (Zombie)
            if (!sentViaSocketAtLeastOnce)
            {
                await SendPushNotificationBackup(log.EmployeeId, messageContent);
            }

            return true;
        }

        private async Task SendPushNotificationBackup(string employeeId, string messageContent)
        {
            // Quét từ Repository lấy danh sách FCM Token của các máy đang kích hoạt (IsActive == true)
            var activeDeviceTokens = await _deviceRepo.GetActiveDeviceTokensAsync(employeeId);

            foreach (var token in activeDeviceTokens)
            {
                // Thực thi gọi thư viện Firebase Admin SDK để đẩy tin dữ liệu High Priority xuống máy nhân viên
                // await _fcmService.SendDataMessageAsync(token, "payload", messageContent);
            }
        }
    }
}
