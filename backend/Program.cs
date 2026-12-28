using Accounting.BackOffice.Api.Data;
using Accounting.BackOffice.Api.Repositories;
using Accounting.BackOffice.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IMonthlyPaymentRepository, MonthlyPaymentRepository>();
builder.Services.AddScoped<IMonthlyPaymentService, MonthlyPaymentService>();

var app = builder.Build();

var timeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Athens");
var currentYear = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZone).Year;

using (var scope = app.Services.CreateScope())
{
    var paymentService = scope.ServiceProvider.GetRequiredService<IMonthlyPaymentService>();
    await paymentService.EnsureYearAsync(currentYear);
}

app.MapControllers();

app.Run();
