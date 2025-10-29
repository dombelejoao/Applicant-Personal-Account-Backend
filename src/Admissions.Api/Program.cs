using NLog.Web;
using Microsoft.EntityFrameworkCore;
using Shared.Infrastructure.Observability;
using Admissions.Api.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Host.UseNLog();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AdmissionsDbContext>(o => o.UseNpgsql(builder.Configuration.GetConnectionString("Db")));

builder.Services.AddDefaultHealthChecks();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.MapDefaultHealthEndpoints();
app.Run();

