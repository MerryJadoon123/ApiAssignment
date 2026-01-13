using ApiAssingmet.Data;
using Microsoft.EntityFrameworkCore;

namespace ApiAssingmet.Middleware;

public class ApiKeyAuthMiddleware : IMiddleware
{
    private readonly AppDbContext _db;
    public ApiKeyAuthMiddleware(AppDbContext db) => _db = db;

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        if (!context.Request.Headers.TryGetValue("X-API-KEY", out var apiKeyValues) || apiKeyValues.Count == 0)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Missing X-API-KEY");
            return;
        }

        var apiKey = apiKeyValues.ToString(); // ✅ FIX: StringValues -> string

        var customer = await _db.Customers
            .Include(c => c.TierPlan)
            .FirstOrDefaultAsync(c => c.ApiKey == apiKey && c.IsActive);

        if (customer is null)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Invalid API key");
            return;
        }

        context.Items["Customer"] = customer;
        await next(context);
    }
}
