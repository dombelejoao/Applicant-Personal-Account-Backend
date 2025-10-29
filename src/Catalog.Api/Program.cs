using Microsoft.EntityFrameworkCore;
using Quartz;
using Shared.Infrastructure.Observability;
using Catalog.Api.Data;
using Catalog.Api.Jobs;
using NLog.Web;


var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();
builder.Host.UseNLog();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<CatalogDbContext>(o => o.UseNpgsql(builder.Configuration.GetConnectionString("Db")));

// Quartz job
builder.Services.AddQuartz(q =>
{
    q.UseMicrosoftDependencyInjectionJobFactory();
    var jobKey = new JobKey("CatalogSync");
    q.AddJob<CatalogSyncJob>(opts => opts.WithIdentity(jobKey));
    q.AddTrigger(t => t
        .ForJob(jobKey)
        .WithIdentity("CatalogSync-trigger")
        .WithCronSchedule(builder.Configuration["Jobs:CatalogSync:Cron"] ?? "0 0 3 * * ?"));
});
builder.Services.AddQuartzHostedService();

builder.Services.AddDefaultHealthChecks();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.MapDefaultHealthEndpoints();
app.Run();

