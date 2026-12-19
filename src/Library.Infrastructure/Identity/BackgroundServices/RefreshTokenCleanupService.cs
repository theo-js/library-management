using Library.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Library.Infrastructure.Identity.BackgroundServices;

public sealed class RefreshTokenCleanupService(
    IServiceScopeFactory scopeFactory,
    ILogger<RefreshTokenCleanupService> logger
) : BackgroundService
{
    private readonly TimeSpan _interval = TimeSpan.FromHours(24);
    private readonly TimeSpan _retentionPeriod = TimeSpan.FromDays(30);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(_interval);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await CleanupAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An error occurred while cleaning refresh tokens.");
            }

            try
            {
                await timer.WaitForNextTickAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }
    }

    private async Task CleanupAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var retentionDate = DateTime.UtcNow - _retentionPeriod;

        var deletedCount = await dbContext
            .RefreshTokens.Where(token =>
                token.ExpiresAt < retentionDate
                || (token.RevokedAt != null && token.RevokedAt < retentionDate)
            )
            .ExecuteDeleteAsync(cancellationToken);

        logger.LogInformation(
            "Refresh token cleanup completed. {Count} tokens deleted.",
            deletedCount
        );
    }
}
