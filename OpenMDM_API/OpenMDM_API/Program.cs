using EntityFramework.Core.Extension;
using OpenMDM_API.Extensions;
using OpenMDM_API.Services;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.SystemConsole.Themes;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSignalR();
builder.Services.AddMdmDataServices(builder.Configuration);
builder.Services.AddMdmDataRepositories(builder.Configuration);
builder.Services.AddMdmServices(builder.Configuration);
builder.Services.AddOpenApi();

builder.Logging.AddSerilog();
Log.Logger = new LoggerConfiguration()
                      .MinimumLevel.Debug()
                      .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                      .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
                      .MinimumLevel.Override("System", LogEventLevel.Warning)
                      .MinimumLevel.Override("Microsoft.AspNetCore.Authentication", LogEventLevel.Information)
                      .Enrich.FromLogContext()
                      // uncomment to write to Azure diagnostics stream
                      .WriteTo.File(
                          Path.Combine(Directory.GetCurrentDirectory(), "Log", "WebAdmin.txt"),
                          fileSizeLimitBytes: 10000000,
                          rollOnFileSizeLimit: true,
                          rollingInterval: RollingInterval.Hour,
                          shared: true,
                          flushToDiskInterval: TimeSpan.FromSeconds(1),
                          outputTemplate: "[{Timestamp:HH:mm:ss} {Level}] {SourceContext}{NewLine}{Message:lj}{NewLine}{Exception}{NewLine}")
                      .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level}] {SourceContext}{NewLine}{Message:lj}{NewLine}{Exception}{NewLine}", theme: AnsiConsoleTheme.Code)
                      .CreateLogger();

builder.Host.UseSerilog();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseMdmSwaggerUi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapMdmHealthCheckEndpoints();
app.MapControllers();
app.MapHub<MdmHub>("/mdmhub");

app.Run();
