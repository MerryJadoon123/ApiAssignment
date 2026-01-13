using ApiAssingmet.Data;
using ApiAssingmet.Data.Entities;

namespace ApiAssingmet.Middleware;

public class UsageLoggingMiddleware : IMiddleware
{
    private readonly AppDbContext _db;
    public UsageLoggingMiddleware(AppDbContext db) => _db = db;

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        await next(context);

        // Only log success (2xx)
        if (context.Response.StatusCode < 200 || context.Response.StatusCode >= 300)
            return;

        var customer = context.Items["Customer"] as dynamic;

        var userId = context.Request.Headers.TryGetValue("X-USER-ID", out var u) ? u.ToString() : "anonymous";
        var endpoint = $"{context.Request.Method} {context.Request.Path}";

        // ApiLogs entity ka constructor aap ke fields ke mutabiq set karna
        _db.ApiUsageLogs.Add(new ApiLogs
        {
            CustomerId = customer.Id,
            UserId = userId,
            Endpoint = endpoint,
            TimestampUtc = DateTime.UtcNow
        });

        await _db.SaveChangesAsync(context.RequestAborted);
    }
}
