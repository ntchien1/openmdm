using EntityFramework.Core.Repositories;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using OpenMDM_API.Services;

namespace OpenMDM_API.Extensions
{
    public static class ServiceRegistration
    {
        public static IEndpointRouteBuilder MapMdmHealthCheckEndpoints(this IEndpointRouteBuilder endpoints)
        {
            // 1. Endpoint tổng quát trả về kết quả nhanh (Healthy/Unhealthy)
            endpoints.MapHealthChecks("/health");

            // 2. Endpoint chi tiết trả về cấu trúc JSON phục vụ Dashboard
            endpoints.MapHealthChecks("/health/details", new HealthCheckOptions
            {
                ResponseWriter = async (context, report) =>
                {
                    context.Response.ContentType = "application/json";

                    var response = new
                    {
                        Status = report.Status.ToString(),
                        TotalDurationMs = report.TotalDuration.TotalMilliseconds,
                        Entries = report.Entries.Select(e => new
                        {
                            Database = e.Key,
                            Status = e.Value.Status.ToString(),
                            DurationMs = e.Value.Duration.TotalMilliseconds,
                            Description = e.Value.Description
                        })
                    };

                    await context.Response.WriteAsJsonAsync(response);
                }
            });

            return endpoints;
        }

        public static IServiceCollection AddMdmServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Đăng ký các Repositories vào hệ thống Dependency Injection
            services.AddScoped<IDeviceService, DeviceService>();
            services.AddScoped<IAttendanceService, AttendanceService>();

            return services;
        }
    }
}
