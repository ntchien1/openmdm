using System.ComponentModel.DataAnnotations;

namespace EntityFramework.Core.Entity
{
    public class AttendanceLog
    {
        [Key]
        public long Id { get; set; }

        [Required]
        [StringLength(50)]
        public string EmployeeId { get; set; } = null!;

        [Required]
        [StringLength(10)]
        public string Direction { get; set; } = null!; // "IN" hoặc "OUT"

        [Required]
        public DateTime Timestamp { get; set; }
    }
}
