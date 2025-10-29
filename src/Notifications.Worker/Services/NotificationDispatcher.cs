using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Threading;
using System.Threading.Tasks;

namespace Notifications.Worker.Services;

public class NotificationDispatcher : BackgroundService
{
  private readonly ILogger<NotificationDispatcher> _logger;

  public NotificationDispatcher(ILogger<NotificationDispatcher> logger)
  {
    _logger = logger;
  }

  protected override async Task ExecuteAsync(CancellationToken stoppingToken)
  {
    while (!stoppingToken.IsCancellationRequested)
    {
      _logger.LogInformation("Polling notifications...");
      await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
    }
  }
}
