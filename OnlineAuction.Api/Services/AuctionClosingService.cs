namespace OnlineAuction.Api.Services;

/// <summary>Фонова задача: автоматично закриває аукціони, час яких вичерпано.</summary>
public class AuctionClosingService(IAuctionService auctions, ILogger<AuctionClosingService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(10));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                var closed = await auctions.CloseExpiredLotsAsync();
                if (closed > 0) logger.LogInformation("Автоматично закрито лотів: {Count}", closed);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Помилка автоматичного закриття торгів");
            }
        }
    }
}
