using Accounting.BackOffice.Data;
using Accounting.BackOffice.Filters;
using Accounting.BackOffice.Repositories;
using Accounting.BackOffice.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Text;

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

try
{
    _ = new NpgsqlConnectionStringBuilder(connectionString);
}
catch (ArgumentException)
{
    throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not a valid PostgreSQL connection string.");
}

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddControllers(options =>
    options.Filters.AddService<AntiforgeryValidationFilter>());
builder.Services.AddScoped<AntiforgeryValidationFilter>();
builder.Services.AddAntiforgery(options => options.HeaderName = "X-CSRF-TOKEN");
builder.Services.AddProblemDetails();
builder.Services.AddAuthorization(options =>
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build());

builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<IMonthlyPaymentRepository, MonthlyPaymentRepository>();
builder.Services.AddScoped<PaymentService>();

builder.Services.AddIdentityApiEndpoints<IdentityUser>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.Lockout.AllowedForNewUsers = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
})
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest
        : CookieSecurePolicy.Always;
    options.SlidingExpiration = true;
});

var app = builder.Build();

var resetEmployeePassword = args.Contains("--reset-employee-password", StringComparer.Ordinal);
if (args.Contains("--create-employee", StringComparer.Ordinal) || resetEmployeePassword)
{
    await using var scope = app.Services.CreateAsyncScope();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

    Console.Write("Employee email: ");
    var email = Console.ReadLine()?.Trim();
    if (string.IsNullOrWhiteSpace(email))
    {
        throw new InvalidOperationException("An employee email is required.");
    }

    IdentityUser? employee = null;
    if (resetEmployeePassword)
    {
        employee = await userManager.FindByEmailAsync(email);
        if (employee is null)
        {
            Console.Error.WriteLine("No employee account exists for that email.");
            Environment.ExitCode = 1;
            await app.DisposeAsync();
            return;
        }
    }

    Console.Write(resetEmployeePassword ? "New password: " : "Password: ");
    var password = ReadPassword();
    Console.WriteLine();

    IdentityResult result;
    if (resetEmployeePassword)
    {
        Console.Write("Confirm new password: ");
        var confirmation = ReadPassword();
        Console.WriteLine();
        if (password != confirmation)
        {
            Console.Error.WriteLine("Passwords do not match. No changes were made.");
            Environment.ExitCode = 1;
            await app.DisposeAsync();
            return;
        }

        var token = await userManager.GeneratePasswordResetTokenAsync(employee!);
        // ResetPasswordAsync persists these changes only after validating the token and password.
        employee!.AccessFailedCount = 0;
        employee.LockoutEnd = null;
        result = await userManager.ResetPasswordAsync(employee, token, password);
    }
    else
    {
        result = await userManager.CreateAsync(new IdentityUser
        {
            UserName = email,
            Email = email,
        }, password);
    }

    if (!result.Succeeded)
    {
        foreach (var error in result.Errors)
        {
            Console.Error.WriteLine(error.Description);
        }

        Environment.ExitCode = 1;
    }
    else
    {
        Console.WriteLine(resetEmployeePassword
            ? "Employee password reset. Account lockout and failed attempts cleared."
            : "Employee account created.");
    }

    await app.DisposeAsync();
    return;
}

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
    Console.WriteLine(canConnect
        ? "PostgreSQL connection succeeded."
        : "PostgreSQL connection failed. Check database availability and configuration.");
    Environment.ExitCode = canConnect ? 0 : 1;
    await app.DisposeAsync();
    return;
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler();
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapStaticAssets().AllowAnonymous();
app.MapFallbackToFile("index.html").AllowAnonymous();

app.Run();

static string ReadPassword()
{
    var password = new StringBuilder();
    while (true)
    {
        var key = Console.ReadKey(intercept: true);
        if (key.Key == ConsoleKey.Enter)
        {
            return password.ToString();
        }

        if (key.Key == ConsoleKey.Backspace)
        {
            if (password.Length > 0)
            {
                password.Length--;
            }

            continue;
        }

        if (!char.IsControl(key.KeyChar))
        {
            password.Append(key.KeyChar);
        }
    }
}
