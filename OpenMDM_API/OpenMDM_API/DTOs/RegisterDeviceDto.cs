using System.ComponentModel.DataAnnotations;

namespace OpenMDM_API.DTOs
{
    public class RegisterDeviceDto
    {
        [Required(ErrorMessage = "Mã nhân viên không được để trống.")]
        [StringLength(50, ErrorMessage = "Mã nhân viên không được vượt quá 50 ký tự.")]
        public string EmployeeId { get; set; } = null!;

        [Required(ErrorMessage = "Họ và tên không được để trống.")]
        [StringLength(100, ErrorMessage = "Họ và tên không được vượt quá 100 ký tự.")]
        public string FullName { get; set; } = null!;

        /// <summary>
        /// FCM Token sinh ra từ Firebase SDK trên thiết bị Android
        /// </summary>
        [Required(ErrorMessage = "Token thiết bị không được để trống.")]
        [StringLength(255, ErrorMessage = "Token thiết bị quá dài.")]
        public string DeviceId { get; set; } = null!;

        /// <summary>
        /// Tên dòng máy (Ví dụ: "Samsung Galaxy S24 Ultra", "Pixel 8 Pro")
        /// Trường này không bắt buộc, phục vụ quản trị trực quan
        /// </summary>
        [StringLength(100, ErrorMessage = "Tên dòng máy không được vượt quá 100 ký tự.")]
        public string? DeviceModel { get; set; }
    }
}
