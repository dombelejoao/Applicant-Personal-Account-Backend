using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NLog.Web;
using Shared.Infrastructure.Email;
using Notifications.Worker.Services;

namespace Notifications.Worker;

public class Program
{
  public static async Task Main(string[] args)
  {
    var builder = Host.CreateDefaultBuilder(args)
        .ConfigureLogging(logging =>
        {
          logging.ClearProviders();
          logging.SetMinimumLevel(LogLevel.Information);
        })
        .UseNLog()
        .ConfigureServices((context, services) =>
        {
          // Register email sender and background service
          services.AddSingleton<IEmailSender, SmtpEmailSender>();
          services.AddHostedService<NotificationDispatcher>();
        });

    await builder.Build().RunAsync();
  }
}
