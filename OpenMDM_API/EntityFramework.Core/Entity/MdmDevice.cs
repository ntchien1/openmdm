using System.ComponentModel.DataAnnotations;

namespace EntityFramework.Core.Entity
{
    public class MdmDevice
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [StringLength(50)]
        public string EmployeeId { get; set; } = null!;

        /// <summary>
        /// Token định danh duy nhất của thiết bị cấp bởi Firebase (FCM Token)
        /// Dùng làm địa chỉ đích khi đẩy Push Notification đánh thức App
        /// </summary>
        [Required]
        [StringLength(255)]
        public string DeviceId { get; set; } = null!;

        /// <summary>
        /// Thông tin bổ sung (Ví dụ: "Samsung S24", "Pixel 8") để quản trị viên dễ quản lý
        /// </summary>
        [StringLength(100)]
        public string? DeviceModel { get; set; }

        [Required]
        public DateTime RegisteredAt { get; set; }

        /// <summary>
        /// Trạng thái thiết bị (Ví dụ: true = Đang hoạt động, false = Đã hủy đăng ký/Đổi máy)
        /// </summary>
        public bool IsActive { get; set; } = true;
    }
}
