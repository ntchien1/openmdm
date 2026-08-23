using EntityFramework.Core.Entity;
using EntityFramework.Core.Repositories;
using OpenMDM_API.DTOs;

namespace OpenMDM_API.Services
{
    public class DeviceService : IDeviceService
    {
        private readonly IMdmDeviceRepository _deviceRepo;
        private readonly IUserStatusRepository _statusRepo;
        private readonly ICacheRepository _cacheRepo;

        public DeviceService(
            IMdmDeviceRepository deviceRepo,
            IUserStatusRepository statusRepo,
            ICacheRepository cacheRepo)
        {
            _deviceRepo = deviceRepo;
            _statusRepo = statusRepo;
            _cacheRepo = cacheRepo;
        }

        public async Task<bool> RegisterDeviceAsync(RegisterDeviceDto dto, CancellationToken cancellationToken = default)
        {
            // 1. Xử lý lưu thông tin thiết bị (MariaDB)
            var existingDevice = await _deviceRepo.GetByDeviceIdAsync(dto.DeviceId, cancellationToken);
            if (existingDevice == null)
            {
                var newDevice = new MdmDevice
                {
                    EmployeeId = dto.EmployeeId,
                    DeviceId = dto.DeviceId,
                    DeviceModel = dto.DeviceModel,
                    RegisteredAt = DateTime.UtcNow,
                    IsActive = true
                };
                await _deviceRepo.AddAsync(newDevice, cancellationToken);
            }
            else
            {
                existingDevice.EmployeeId = dto.EmployeeId;
                existingDevice.DeviceModel = dto.DeviceModel;
                existingDevice.IsActive = true;
                _deviceRepo.Update(existingDevice);
            }

            // 2. Xử lý trạng thái nhân viên (Khởi tạo OUT mặc định nếu là người mới)
            var userStatus = await _statusRepo.GetByIdAsync(dto.EmployeeId, cancellationToken);
            bool isNewUser = userStatus == null;

            await _statusRepo.UpsertStatusAsync(dto.EmployeeId, dto.FullName, userStatus?.CurrentStatus ?? "OUT", cancellationToken);

            // 3. Thực thi lưu xuống MariaDB vật lý và hứng kết quả theo ý bạn (Task<int>)
            int rowsAffected = await _deviceRepo.SaveChangesAsync(cancellationToken);

            // Nếu lưu DB thành công hoặc là thiết bị cũ đăng ký lại không làm đổi cấu trúc dữ liệu bản ghi
            if (rowsAffected > 0 || !isNewUser)
            {
                // Nếu là nhân viên mới tinh, sưởi ấm sẵn Cache Redis thông qua CacheRepository
                if (isNewUser)
                {
                    await _cacheRepo.SetUserStatusAsync(dto.EmployeeId, "OUT", null, cancellationToken);
                }
                return true;
            }

            return false;
        }
    }
}
