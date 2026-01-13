using ApiAssingmet.Services;

namespace ApiAssingmet.Middleware;

public class TierEnforcementMiddleware : IMiddleware
{
    private readonly IRateLimiter _rateLimiter;
    private readonly IQuotaService _quota;

    public TierEnforcementMiddleware(IRateLimiter rateLimiter, IQuotaService quota)
    {
        _rateLimiter = rateLimiter;
        _quota = quota;
    }

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var customer = context.Items["Customer"] as dynamic;
        var tier = customer.TierPlan; // change if your property name differs

        // Rate limit (429)
        if (!_rateLimiter.TryConsume(customer.Id.ToString(), (int)tier.RateLimitPerSecond))
        {
            context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
            await context.Response.WriteAsync("Rate limit exceeded");
            return;
        }

        // Monthly quota (429)
        if (!await _quota.IsUnderMonthlyQuotaAsync((int)customer.Id, (int)tier.MonthlyQuota, context.RequestAborted))
        {
            context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
            await context.Response.WriteAsync("Monthly quota exceeded");
            return;
        }

        await next(context);
    }
}
