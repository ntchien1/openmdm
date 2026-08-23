using EntityFramework.Core.Entity;
using Microsoft.EntityFrameworkCore;

namespace EntityFramework.Core
{
    public class MdmDbContext : DbContext
    {
        public MdmDbContext(DbContextOptions<MdmDbContext> options) : base(options)
        {
        }

        public DbSet<UserStatus> UserStatuses { get; set; } = null!;
        public DbSet<AttendanceLog> AttendanceLogs { get; set; } = null!;
        public DbSet<MdmDevice> MdmDevices { get; set; } = null!; // <-- Thêm bảng mới ở đây

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Tối ưu Index cho bảng Log chấm công
            modelBuilder.Entity<AttendanceLog>()
                .HasIndex(log => new { log.EmployeeId, log.Timestamp })
                .HasDatabaseName("IX_AttendanceLog_EmployeeId_Timestamp");

            // 2. Tối ưu Index cho bảng Thiết bị MDM
            modelBuilder.Entity<MdmDevice>()
                .HasIndex(d => d.DeviceId)
                .IsUnique() // Đảm bảo một Token Firebase không bị trùng lặp ở 2 dòng dữ liệu
                .HasDatabaseName("UX_MdmDevice_DeviceId");

            modelBuilder.Entity<MdmDevice>()
                .HasIndex(d => d.EmployeeId)
                .HasDatabaseName("IX_MdmDevice_EmployeeId"); // Tăng tốc khi tìm tất cả máy của 1 nhân viên
        }
    }
}
