using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using ReportCardSystem.Data;
using ReportCardSystem.Services;
using Rotativa.AspNetCore;
//using Rotativa.AspNetCore;
//using Rotativa.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Cookie Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";          // if not logged in
        options.AccessDeniedPath = "/Account/AccessDenied"; // if no permission
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

//builder.Services.AddScoped<IReportService, ReportService>();

var app = builder.Build();

// Middleware pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

RotativaConfiguration.Setup(app.Environment.WebRootPath, "Rotativa");

//app.UseRotativa(config =>
//{
//    config.BinaryPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Rotativa");
//});

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
