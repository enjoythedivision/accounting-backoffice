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
using Accounting.BackOffice.Api.Security;
using Microsoft.Data.SqlClient;
using System.Globalization;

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
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException("Missing DefaultConnection.");

if (builder.Environment.IsProduction())
{
    var sqlConnection = new SqlConnectionStringBuilder(connectionString);
    var encryptValue = Convert.ToString(sqlConnection["Encrypt"], CultureInfo.InvariantCulture);
    var encryptionEnabled = bool.TryParse(encryptValue, out var encryptBoolean)
        ? encryptBoolean
        : string.Equals(encryptValue, "Mandatory", StringComparison.OrdinalIgnoreCase)
            || string.Equals(encryptValue, "Strict", StringComparison.OrdinalIgnoreCase);

    if (!encryptionEnabled || sqlConnection.TrustServerCertificate)
        throw new InvalidOperationException(
            "Production SQL connections must encrypt traffic and validate the server certificate.");
}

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
builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequiredLength = 14;
    options.Password.RequiredUniqueChars = 4;
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;
    options.User.RequireUniqueEmail = true;
});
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

builder.Services.AddSingleton<BillingYearWorker>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<BillingYearWorker>());

var app = builder.Build();

if (args.Length == 1 && args[0] == "provision-user")
{
    Environment.ExitCode = await UserProvisioningCommand.RunAsync(app.Services);
    await app.DisposeAsync();
    return;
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

// An authenticated request can arrive before the first background check finishes.
app.Use(async (context, next) =>
{
    var path = context.Request.Path;
    if (context.User.Identity?.IsAuthenticated == true &&
        (path.StartsWithSegments("/api/MonthlyPayment") || path.StartsWithSegments("/api/Clients")))
    {
        var billing = context.RequestServices.GetRequiredService<BillingYearWorker>();
        await billing.EnsureCurrentYearAsync(context.RequestAborted);
    }
    await next();
});

app.MapControllers();

app.MapFallbackToFile("index.html").AllowAnonymous();

app.Run();
