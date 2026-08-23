namespace OpenMDM_API.Extensions
{
    public static class SwaggerEndpointExtensions
    {
        public static IApplicationBuilder UseMdmSwaggerUi(this IApplicationBuilder app)
        {
            // Kích hoạt giao diện trực quan Swagger UI
            app.UseSwaggerUI(options =>
            {
                // Trỏ đường dẫn lấy file JSON từ endpoint OpenAPI v1 mặc định của .NET
                options.SwaggerEndpoint("/openapi/v1.json", "OpenMDM API v1");

                // Cấu hình để khi vào link gốc http://localhost:{port}/swagger sẽ mở giao diện ngay
                options.RoutePrefix = "swagger";
            });

            return app;
        }
    }
}
