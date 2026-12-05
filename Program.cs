using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using order_management_system.Data;
using order_management_system.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/Login";
    options.ExpireTimeSpan = TimeSpan.FromDays(1);
    options.SlidingExpiration = true;
});
builder.Services.AddAuthorization(options => options.FallbackPolicy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString)) throw new InvalidOperationException("ConnectionStrings:DefaultConnection konfiqurasiya edilməyib.");
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    // A first migration will create the schema and future migrations evolve it safely.
    await db.Database.MigrateAsync();
    var configuredUsers = builder.Configuration.GetSection("Users").Get<List<UserSeed>>() ?? new();
    var hasher = new PasswordHasher<AppUser>();
    foreach (var seed in configuredUsers.Where(x => !string.IsNullOrWhiteSpace(x.Username) && !string.IsNullOrWhiteSpace(x.Password)))
    {
        if (await db.Users.IgnoreQueryFilters().AnyAsync(x => x.Username == seed.Username)) continue;
        var user = new AppUser { Username = seed.Username, DisplayName = string.IsNullOrWhiteSpace(seed.DisplayName) ? seed.Username : seed.DisplayName };
        user.PasswordHash = hasher.HashPassword(user, seed.Password);
        db.Users.Add(user);
    }
    await db.SaveChangesAsync();
}
if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/Home/Error"); app.UseHsts(); }
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();

public sealed class UserSeed { public string Username { get; set; } = ""; public string Password { get; set; } = ""; public string? DisplayName { get; set; } public string Role { get; set; } = "User"; }
