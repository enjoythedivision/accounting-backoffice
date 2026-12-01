using Accounting.BackOffice.Data;
using Microsoft.EntityFrameworkCore;
using Accounting.BackOffice.Repositories;
using Accounting.BackOffice.Services;
using Npgsql;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
var databaseUrl = builder.Configuration["DATABASE_URL"];
if (builder.Environment.IsDevelopment() && string.IsNullOrWhiteSpace(databaseUrl))
{
    databaseUrl = DevelopmentDatabaseUrl.Read(builder.Environment.ContentRootPath);
}
if (!string.IsNullOrWhiteSpace(databaseUrl))
{
    connectionString = NeonConnectionString.FromUrl(databaseUrl);
}

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "DATABASE_URL or ConnectionStrings:DefaultConnection is required. Configure Neon environment variables or development User Secrets.");
}

// Validate syntax without including configuration values in the exception.
try
{
    _ = new NpgsqlConnectionStringBuilder(connectionString);
}
catch (ArgumentException)
{
    throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not a valid PostgreSQL connection string.");
}

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(connectionString));

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Services.AddAuthorization(options =>
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build());

builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<IMonthlyPaymentRepository, MonthlyPaymentRepository>();
builder.Services.AddScoped<PaymentService>();

builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
    options.User.RequireUniqueEmail = true)
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.AccessDeniedPath = "/Identity/Account/Login";
});

var app = builder.Build();

// Explicit, read-only connectivity check; never creates schema or applies migrations.
if (args.Contains("--check-database", StringComparer.Ordinal))
{
    await using var scope = app.Services.CreateAsyncScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var canConnect = await dbContext.Database.CanConnectAsync();
    if (canConnect)
    {
        await dbContext.Database.ExecuteSqlRawAsync("SELECT 1");
        Console.WriteLine("PostgreSQL SELECT 1 succeeded through ApplicationDbContext.");
    }
    Console.WriteLine(canConnect ? "PostgreSQL connection succeeded." : "PostgreSQL connection failed. Check database availability and configuration.");
    Environment.ExitCode = canConnect ? 0 : 1;
    await app.DisposeAsync();
    return;
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets().AllowAnonymous();
app.MapRazorPages();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
