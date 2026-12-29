namespace Accounting.BackOffice.Api.Services;

public sealed class BillingYearWorker(IServiceScopeFactory scopes, ILogger<BillingYearWorker> logger)
    : BackgroundService
{
    private readonly TimeZoneInfo athens = TimeZoneInfo.FindSystemTimeZoneById("Europe/Athens");
    private readonly SemaphoreSlim gate = new(1, 1);
    private volatile int completedYear;

    public async Task EnsureCurrentYearAsync(CancellationToken cancellationToken)
    {
        var year = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, athens).Year;
        if (completedYear >= year) return;

        await gate.WaitAsync(cancellationToken);
        try
        {
            if (completedYear >= year) return;
            using var scope = scopes.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IMonthlyPaymentService>();
            await service.EnsureYearAsync(year);
            completedYear = year;
        }
        finally
        {
            gate.Release();
        }
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await EnsureCurrentYearAsync(stoppingToken);
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                // A failed transaction (including a competing revision) retries in a fresh scope.
                logger.LogError(ex, "Annual billing failed. Retrying in one minute.");
            }

            // Only check the clock. A completed year does not query SQL again.
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
    }
}
