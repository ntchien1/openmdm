using System.ComponentModel.DataAnnotations;

namespace OpenMDM_API.DTOs
{
    public class AttendanceLogDto
    {
        [Required(ErrorMessage = "Mã nhân viên không được để trống.")]
        [StringLength(50, ErrorMessage = "Mã nhân viên không được vượt quá 50 ký tự.")]
        public string EmployeeId { get; set; } = null!;

        /// <summary>
        /// Hướng chấm công: Chỉ chấp nhận giá trị "IN" hoặc "OUT"
        /// </summary>
        [Required(ErrorMessage = "Hướng chấm công (Direction) không được để trống.")]
        [RegularExpression("^(IN|OUT)$", ErrorMessage = "Hướng chấm công bắt buộc phải là 'IN' hoặc 'OUT'.")]
        public string Direction { get; set; } = null!; // "IN" hoặc "OUT"

        /// <summary>
        /// Tên nhân viên do máy chấm công đẩy kèm (nếu có). 
        /// Trường này có thể null nếu máy chấm công đời cũ chỉ đẩy Mã số nhân viên.
        /// </summary>
        [StringLength(100)]
        public string? EmployeeName { get; set; }
    }
}
