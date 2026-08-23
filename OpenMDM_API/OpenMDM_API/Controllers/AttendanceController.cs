using Microsoft.AspNetCore.Mvc;
using OpenMDM_API.DTOs;
using OpenMDM_API.Services;

namespace OpenMDM_API.Controllers
{
    [ApiController]
    [Route("api/attendance")]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService _attendanceService;

        public AttendanceController(IAttendanceService attendanceService)
        {
            _attendanceService = attendanceService;
        }

        /// <summary>
        /// API tiếp nhận log chấm công từ thiết bị phần cứng tại cửa ra vào
        /// Endpoint: POST /api/attendance/log
        /// </summary>
        [HttpPost("log")]
        public async Task<IActionResult> ReceiveAttendanceLog([FromBody] AttendanceLogDto dto, CancellationToken cancellationToken)
        {
            // .NET Core tự động kiểm tra tính hợp lệ của DTO qua [Required] và [RegularExpression]
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Đẩy luồng xử lý sang Service
            bool result = await _attendanceService.ProcessAttendanceLogAsync(dto, cancellationToken);

            if (result)
            {
                return Ok(new { success = true, message = "Xử lý nhật ký chấm công và phát lệnh thành công." });
            }

            // Trường hợp lỗi tầng ghi đĩa vật lý vật MariaDB
            return StatusCode(500, new { success = false, message = "Không thể ghi nhận dữ liệu vào cơ sở dữ liệu hệ thống." });
        }
    }
}
