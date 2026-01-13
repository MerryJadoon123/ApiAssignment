using ApiAssingmet.Data;
using ApiAssingmet.Jobs;
using ApiAssingmet.Middleware;
using ApiAssingmet.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();

// ✅ Swagger with API-Key auth support
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ApiAssingmet",
        Version = "v1"
    });

    // This adds the "Authorize" button
    c.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
    {
        Description = "Enter API Key in this format: free-key-123",
        Name = "X-API-KEY",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "ApiKey"
                }
            },
            Array.Empty<string>()
        }
    });
});

// EF
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

// Memory cache + services
builder.Services.AddMemoryCache();
builder.Services.AddScoped<IRateLimiter, RateLimiter>();
builder.Services.AddScoped<IQuotaService, QuotaService>();

// Middleware
builder.Services.AddScoped<ApiKeyAuthMiddleware>();
builder.Services.AddScoped<TierEnforcementMiddleware>();
builder.Services.AddScoped<UsageLoggingMiddleware>();
builder.Services.AddHostedService<MonthlyUsageSummarizer>();


var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "ApiAssingmet v1");
});
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}
// Order: Auth -> Enforce -> Endpoint -> Log
app.Use(async (ctx, next) =>
{
    await ctx.RequestServices.GetRequiredService<ApiKeyAuthMiddleware>().InvokeAsync(ctx, next);
});
app.Use(async (ctx, next) =>
{
    await ctx.RequestServices.GetRequiredService<TierEnforcementMiddleware>().InvokeAsync(ctx, next);
});
app.Use(async (ctx, next) =>
{
    await ctx.RequestServices.GetRequiredService<UsageLoggingMiddleware>().InvokeAsync(ctx, next);
});

// Demo endpoints
app.MapGet("/api/resourceA", () => Results.Ok(new { ok = true, resource = "A" }));
app.MapGet("/api/resourceB", () => Results.Ok(new { ok = true, resource = "B" }));

app.Run();

public partial class Program { }
