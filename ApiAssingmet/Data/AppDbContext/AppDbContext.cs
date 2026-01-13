using ApiAssingmet.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApiAssingmet.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Tier> TierPlans => Set<Tier>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<ApiLogs> ApiUsageLogs => Set<ApiLogs>();
    public DbSet<MonthlySummary> MonthlyUsageSummaries => Set<MonthlySummary>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Customer>()
            .HasIndex(c => c.ApiKey)
            .IsUnique();

        // Seed tiers
        modelBuilder.Entity<Tier>().HasData(
            new Tier { Id = 1, Name = "Free", MonthlyQuota = 100, RateLimitPerSecond = 2, MonthlyPrice = 0 },
            new Tier { Id = 2, Name = "Pro", MonthlyQuota = 100000, RateLimitPerSecond = 10, MonthlyPrice = 50 }
        );

        // Seed customers (demo keys)
        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, Name = "Acme (Free)", ApiKey = "free-key-123", TierPlanId = 1, IsActive = true },
            new Customer { Id = 2, Name = "ZenCorp (Pro)", ApiKey = "pro-key-456", TierPlanId = 2, IsActive = true }
        );
    }
}
