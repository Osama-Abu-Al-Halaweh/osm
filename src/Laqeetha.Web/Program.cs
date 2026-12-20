using Laqeetha.Web.DataAccess.Context;
using Laqeetha.Web.DataAccess.Repositories;
using Laqeetha.Web.DataAccess.Repositories.Interfaces;
using Laqeetha.Web.DataAccess.Seed;
using Laqeetha.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// MVC: controllers with Razor views (pages) and API controllers under /api.
builder.Services.AddControllersWithViews();

// Clock: code that needs the current time asks for TimeProvider, so tests can replace it with a test clock.
builder.Services.AddSingleton(TimeProvider.System);

// Database: SQL Server through EF Core.
builder.Services.AddDbContext<LaqeethaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity (users and roles stored by EF Core). Cookies and password rules are configured later.
builder.Services.AddIdentityCore<User>(options =>
    {
        options.User.RequireUniqueEmail = true;
    })
    .AddRoles<AppRole>()
    .AddEntityFrameworkStores<LaqeethaDbContext>();

// Repositories and unit of work: one instance per HTTP request (same DbContext).
builder.Services.AddScoped<ILostReportRepository, LostReportRepository>();
builder.Services.AddScoped<IFoundItemRepository, FoundItemRepository>();
builder.Services.AddScoped<IClaimRepository, ClaimRepository>();
builder.Services.AddScoped<IHandoverRepository, HandoverRepository>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped<IAuthorizedOfficerRepository, AuthorizedOfficerRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

var app = builder.Build();

// Development only: create/update the database with the migrations, then add sample data.
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<LaqeethaDbContext>();
    await db.Database.MigrateAsync();
    await DevelopmentSeeder.SeedAsync(db);
}

// Outside Development: friendly error page and HSTS.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// app.UseAuthentication(); // enabled when Identity and cookie authentication are added
app.UseAuthorization();

// API controllers use attribute routes (/api/...).
app.MapControllers();

// Pages use the conventional route.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
