using Accounting.BackOffice.Api.Data;
using System.Threading.RateLimiting;
using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Accounting.BackOffice.Api.Repositories;
using Accounting.BackOffice.Api.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Strict;
});
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure()));

// Keep the certificate separate from the encrypted keys stored in Azure SQL.
if (builder.Configuration["CONTAINER_APP_NAME"] is not null)
{
    var secret = builder.Configuration["DataProtectionCertificate"]
        ?? throw new InvalidOperationException("Missing Data Protection certificate.");
    var certificate = X509CertificateLoader.LoadPkcs12(
        Convert.FromBase64String(secret), null, X509KeyStorageFlags.EphemeralKeySet);

    builder.Services.AddDataProtection()
        .SetApplicationName("PromousasAccounting")
        .PersistKeysToDbContext<AppDbContext>()
        .ProtectKeysWithCertificate(certificate);
}
builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;

    options.ExpireTimeSpan = TimeSpan.FromHours(1);
    options.SlidingExpiration = true;
});
builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IMonthlyPaymentRepository, MonthlyPaymentRepository>();
builder.Services.AddScoped<IMonthlyPaymentService, MonthlyPaymentService>();
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

static RateLimitPartition<string> LimitByIp(HttpContext context, int limit)
{
    var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    return RateLimitPartition.GetFixedWindowLimiter(ip, _ => new FixedWindowRateLimiterOptions
    {
        PermitLimit = limit,
        Window = TimeSpan.FromMinutes(1)
    });
}

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("Login", context => LimitByIp(context, 5));
    options.AddPolicy("Api", context => LimitByIp(context, 40));

    options.OnRejected = (context, _) =>
    {
        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var delay))
            context.HttpContext.Response.Headers.RetryAfter = Math.Ceiling(delay.TotalSeconds).ToString();
        return ValueTask.CompletedTask;
    };
});

var app = builder.Build();

var timeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Athens");
var currentYear = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZone).Year;

using (var scope = app.Services.CreateScope())
{
    var paymentService = scope.ServiceProvider.GetRequiredService<IMonthlyPaymentService>();
    await paymentService.EnsureYearAsync(currentYear);
}

app.Use(async (context, next) =>
{
    context.Response.Headers["X-Robots-Tag"] = "noindex, nofollow";
    await next();
});

app.UseStaticFiles();
app.UseRouting();
app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapFallbackToFile("index.html").AllowAnonymous();

app.Run();
