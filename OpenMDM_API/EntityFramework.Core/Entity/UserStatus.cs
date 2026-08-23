using System.ComponentModel.DataAnnotations;

namespace EntityFramework.Core.Entity
{
    public class UserStatus
    {
        [Key]
        [StringLength(50)]
        public string EmployeeId { get; set; } = null!;

        [Required]
        [StringLength(100)] // Thêm cột tên nhân viên
        public string FullName { get; set; } = null!;

        [Required]
        [StringLength(10)]
        public string CurrentStatus { get; set; } = null!; // "IN" hoặc "OUT"

        [Required]
        public DateTime UpdatedAt { get; set; }
    }
}
