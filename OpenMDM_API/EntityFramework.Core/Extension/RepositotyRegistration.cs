using EntityFramework.Core.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace EntityFramework.Core.Extension
{
    public static class RepositotyRegistration
    {
        public static IServiceCollection AddMdmDataServices(this IServiceCollection services, IConfiguration configuration)
        {
            var DBType = configuration.GetConnectionString("DatabaseType");
            var DbConnection = configuration.GetConnectionString("DbConnection");
            var redisConnection = configuration.GetConnectionString("RedisConnection");

            if (string.IsNullOrEmpty(DbConnection))
            {
                throw new InvalidOperationException("Không tìm thấy chuỗi kết nối 'DbConnection'.");
            }

            if (DBType != "SQLServer" ) DBType = "MariaDB";
            if (DBType == "MariaDB")
            {
                services.AddDbContext<MdmDbContext>(options =>
                    options.UseMySql(DbConnection, ServerVersion.AutoDetect(DbConnection),
                        mySqlOptions => mySqlOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(5), null)
                    ));
            }
            else if (DBType == "SQLServer")
            {
                services.AddDbContext<MdmDbContext>(options =>
                    options.UseSqlServer(DbConnection,
                        sqlServerOptions => sqlServerOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(5), null)
                    ));
            }

            
            if (string.IsNullOrEmpty(redisConnection))
            {
                services.AddMemoryCache();
            }
            else
            {
                var redisOptions = ConfigurationOptions.Parse(redisConnection);
                redisOptions.AbortOnConnectFail = false;
                services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer.Connect(redisOptions));
            }

            // -----------------------------------------------------------------
            // 3. ĐĂNG KÝ HỆ THỐNG KIỂM TRA TÌNH TRẠNG CƠ SỞ DỮ LIỆU (HEALTH CHECKS)
            // -----------------------------------------------------------------
            var healthChecks = services.AddHealthChecks();
            if (DBType == "SQLServer")
            {
                healthChecks.AddSqlServer(
                    connectionString: DbConnection,
                    name: "SQLServer_Storage",
                    failureStatus: Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Unhealthy,
                    tags: new[] { "db", "sqlserver" });
            }
            else
            {
                healthChecks.AddMySql(
                    connectionString: DbConnection,
                    name: "MariaDB_Storage",
                    failureStatus: Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Unhealthy,
                    tags: new[] { "db", "mariadb" });
            }
            if (!string.IsNullOrEmpty(redisConnection))
            {
                healthChecks.AddRedis(
                    redisConnectionString: redisConnection,
                    name: "Redis_Cache",
                    failureStatus: Microsoft.Extensions.Diagnostics.HealthChecks.HealthStatus.Degraded, // Đặt Degraded vì hệ thống có Failover sang MariaDB
                    tags: new[] { "cache", "redis" });
            }

            return services;
        }

        public static IServiceCollection AddMdmDataRepositories(this IServiceCollection services, IConfiguration configuration)
        {
            // Đăng ký các Repositories vào hệ thống Dependency Injection
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IAttendanceLogRepository, AttendanceLogRepository>();
            services.AddScoped<IUserStatusRepository, UserStatusRepository>();
            services.AddScoped<IMdmDeviceRepository, MdmDeviceRepository>();

            var redisConnection = configuration.GetConnectionString("RedisConnection");
            if (!string.IsNullOrEmpty(redisConnection))
            {
                services.AddScoped<ICacheRepository, CacheRepository>();
            }
            else
            {
                services.AddScoped<ICacheRepository, MemoryCacheRepository>();
            }
            return services;
        }
    }
}