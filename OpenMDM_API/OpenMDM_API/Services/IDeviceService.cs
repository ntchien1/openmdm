using OpenMDM_API.DTOs;
namespace OpenMDM_API.Services
{
    public interface IDeviceService
    {
        Task<bool> RegisterDeviceAsync(RegisterDeviceDto dto, CancellationToken cancellationToken = default);
    }
}
