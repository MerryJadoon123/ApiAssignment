using ApiAssingmet.Data;
using Microsoft.EntityFrameworkCore;

namespace ApiAssingmet.Services;

public interface IQuotaService
{
    Task<bool> IsUnderMonthlyQuotaAsync(int customerId, int monthlyQuota, CancellationToken ct);
}

public class QuotaService : IQuotaService
{
    private readonly AppDbContext _db;
    public QuotaService(AppDbContext db) => _db = db;

    public async Task<bool> IsUnderMonthlyQuotaAsync(int customerId, int monthlyQuota, CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        var monthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var nextMonthStart = monthStart.AddMonths(1);

        var used = await _db.ApiUsageLogs
            .Where(x => x.CustomerId == customerId && x.TimestampUtc >= monthStart && x.TimestampUtc < nextMonthStart)
            .CountAsync(ct);

        return used < monthlyQuota;
    }
}
