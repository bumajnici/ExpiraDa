using ExpiraDa.Notifications.Application.Monitoring;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ExpiraDa.Notifications.Infrastructure.Delivery;

/// <summary>Periodically runs the same expiration check exposed by the manual API endpoint.</summary>
public sealed class ExpirationCheckBackgroundService(
    IServiceScopeFactory scopeFactory,
    IOptions<ExpirationCheckOptions> options,
    ILogger<ExpirationCheckBackgroundService> logger) : BackgroundService
{
    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var settings = options.Value;
        if (!settings.Enabled)
        {
            logger.LogInformation("Background expiration checks are disabled.");
            return;
        }

        var intervalMinutes = settings.IntervalMinutes > 0 ? settings.IntervalMinutes : 60;
        if (intervalMinutes != settings.IntervalMinutes)
            logger.LogWarning("Invalid expiration check interval; using the default {IntervalMinutes} minutes.", intervalMinutes);

        logger.LogInformation("Background expiration checks enabled every {IntervalMinutes} minutes.", intervalMinutes);
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(intervalMinutes));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var sender = scope.ServiceProvider.GetRequiredService<ISender>();
                var count = await sender.Send(new RunExpirationCheckCommand(), stoppingToken);
                logger.LogInformation("Background expiration check created {NotificationCount} notifications.", count);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Background expiration check failed; it will retry at the next interval.");
            }
        }
    }
}
