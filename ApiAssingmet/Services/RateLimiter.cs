using Microsoft.Extensions.Caching.Memory;

namespace ApiAssingmet.Services;

public interface IRateLimiter
{
    bool TryConsume(string customerKey, int limitPerSecond);
}

public class RateLimiter : IRateLimiter
{
    private readonly IMemoryCache _cache;
    public RateLimiter(IMemoryCache cache) => _cache = cache;

    public bool TryConsume(string customerKey, int limitPerSecond)
    {
        var secondBucket = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        var key = $"rl:{customerKey}:{secondBucket}";

        var count = _cache.Get<int?>(key) ?? 0;
        if (count >= limitPerSecond) return false;

        _cache.Set(key, count + 1, new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(2)
        });

        return true;
    }
}
