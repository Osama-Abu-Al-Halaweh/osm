var builder = WebApplication.CreateBuilder(args);

// MVC: controllers with Razor views (pages) and API controllers under /api.
builder.Services.AddControllersWithViews();

var app = builder.Build();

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
