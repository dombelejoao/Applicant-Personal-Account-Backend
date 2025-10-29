using Quartz;
using System;
using System.Threading.Tasks;

namespace Catalog.Api.Jobs;

public class CatalogSyncJob : IJob
{
  public Task Execute(IJobExecutionContext context)
  {
    Console.WriteLine($"[CatalogSyncJob] {DateTimeOffset.UtcNow}");
    // TODO: Implement sync logic with external 1C API
    return Task.CompletedTask;
  }
}
