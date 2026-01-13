using ApiAssingmet.Services;
using Microsoft.Extensions.Caching.Memory;
using Xunit;

public class LimiterTest
{
    [Fact]
    public void RateLimiter_Blocks_When_Limit_Exceeded()
    {
        var cache = new MemoryCache(new MemoryCacheOptions());
        var limiter = new RateLimiter(cache);

        Assert.True(limiter.TryConsume("cust1", 2));
        Assert.True(limiter.TryConsume("cust1", 2));
        Assert.False(limiter.TryConsume("cust1", 2));
    }
}
