using EntityFramework.Core.Extension;
using OpenMDM_API.Extensions;
using OpenMDM_API.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSignalR();
builder.Services.AddMdmDataServices(builder.Configuration);
builder.Services.AddMdmDataRepositories(builder.Configuration);
builder.Services.AddMdmServices(builder.Configuration);
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapOpenApi();
app.UseMdmSwaggerUi();

//app.UseHttpsRedirection();
app.UseAuthorization();
app.MapMdmHealthCheckEndpoints();
app.MapControllers();
app.MapHub<MdmHub>("/mdmhub");

app.Run();
