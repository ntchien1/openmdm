using Microsoft.AspNetCore.Mvc;
using OpenMDM_API.DTOs;
using OpenMDM_API.Services;

namespace OpenMDM_API.Controllers
{
    [ApiController]
    [Route("api/mdm")]
    public class MdmController : ControllerBase
    {
        private readonly IDeviceService _deviceService;

        public MdmController(IDeviceService deviceService)
        {
            _deviceService = deviceService;
        }

        /// <summary>
        /// API tiếp nhận yêu cầu đăng ký thiết bị mới từ ứng dụng MDM Android
        /// Endpoint: POST /api/mdm/register-device
        /// </summary>
        [HttpPost("register-device")]
        public async Task<IActionResult> RegisterMdmDevice([FromBody] RegisterDeviceDto dto, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Gọi dịch vụ nghiệp vụ để thực thi lưu và sưởi ấm bộ nhớ đệm
            bool isSuccess = await _deviceService.RegisterDeviceAsync(dto, cancellationToken);

            if (isSuccess)
            {
                return Ok(new { success = true, message = "Đăng ký thiết bị MDM thành công, trạng thái khởi tạo: OUT." });
            }

            return StatusCode(500, new { success = false, message = "Đăng ký thiết bị thất bại tại máy chủ lưu trữ." });
        }
    }
}
