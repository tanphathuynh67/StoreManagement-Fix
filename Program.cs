using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using StoreManagement.Models;

var builder = WebApplication.CreateBuilder(args);

// ====== Services ======
// Add MVC (Controllers + Views)
builder.Services.AddControllersWithViews();

// Nếu muốn thay đổi view mà không phải rebuild trong dev, bật runtime compilation:
// (cần cài package Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation)
#if DEBUG
builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();
#endif

// DbContext: đọc connection string từ appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("Connection string 'DefaultConnection' not found. Check appsettings.json.");
}

// Pomelo MySQL provider - ServerVersion.AutoDetect giúp tự phát hiện version
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));


// Authentication: Cookie (simple)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";      // route đến trang login
        options.LogoutPath = "/Auth/Logout";
        options.AccessDeniedPath = "/Auth/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;

        // Security: cookie hardening
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = Microsoft.AspNetCore.Http.SameSiteMode.Lax;
        // options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // uncomment when using HTTPS in production

        // Optionally set cookie name
        options.Cookie.Name = "StoreMgmtAuth";
    });

// Optional: authorization policies (ví dụ phân quyền)
builder.Services.AddAuthorization(options =>
{
    // policy gọi là "AdminOnly" yêu cầu role "admin" (bạn có thể set role khi signin)
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("admin"));
});

// Optional: nếu bạn cần HttpContextAccessor (ví dụ lấy user id trong dịch vụ)
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// ====== Middleware ======
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Authentication/Authorization middlewares (đặt sau UseRouting, trước endpoint mapping)
app.UseAuthentication();
app.UseAuthorization();

// Optional: show nicer status code pages in dev
if (app.Environment.IsDevelopment())
{
    app.UseStatusCodePages();
}

// Default route (MVC)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// If you also use Razor Pages anywhere, uncomment mapping:
// app.MapRazorPages();

app.Run();
