using ApiAssingmet.Data;
using Microsoft.EntityFrameworkCore;

namespace ApiAssingmet.Jobs;

public class MonthlyUsageSummarizer : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public MonthlyUsageSummarizer(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);

            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var now = DateTime.UtcNow;
            var start = new DateTime(now.Year, now.Month, 1);
            var end = start.AddMonths(1);

            var customers = await db.Customers.Include(c => c.TierPlan).ToListAsync(stoppingToken);

            foreach (var c in customers)
            {
                var count = await db.ApiUsageLogs
                    .CountAsync(x => x.CustomerId == c.Id &&
                                     x.TimestampUtc >= start &&
                                     x.TimestampUtc < end, stoppingToken);

                db.MonthlyUsageSummaries.Add(new()
                {
                    CustomerId = c.Id,
                    Year = now.Year,
                    Month = now.Month,
                    TotalRequests = count,
                    AmountCharged = c.TierPlan.MonthlyPrice
                });
            }

            await db.SaveChangesAsync(stoppingToken);
        }
    }
}
