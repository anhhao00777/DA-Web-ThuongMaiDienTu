using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using EcoWebApp.Data;
using EcoWebApp.Models;

var builder = WebApplication.CreateBuilder(args);

// Đăng ký ApplicationDbContext vào DI Container với Scope mặc định là Scoped
// Điều này báo cho ứng dụng biết: Mỗi khi có request cần DbContext, hãy tạo 1 instance kết nối tới SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Connection")));
    
//builder.Services.AddDefaultIdentity<User>(options => options.SignIn.RequireConfirmedAccount = true).AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddIdentity<User, IdentityRole>(options => {
    options.SignIn.RequireConfirmedAccount = false; //  email
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.User.RequireUniqueEmail = true;

    // Cấu hình tự động khóa tài khoản khi nhập sai
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5); // Khóa 5 phút
    options.Lockout.MaxFailedAccessAttempts = 5; // Nhập sai tối đa 5 lần
    options.Lockout.AllowedForNewUsers = true;
}).AddRoles<IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders().AddDefaultUI()
  .AddErrorDescriber<EcoWebApp.Models.VietnameseIdentityErrorDescriber>();

builder.Services.ConfigureApplicationCookie(options => {
    options.LoginPath = "/Login";
    options.LogoutPath = "/Logout";
    options.AccessDeniedPath = "/AccessDenied";
    options.SlidingExpiration = true;
    options.ExpireTimeSpan = TimeSpan.FromDays(14);
});
builder.Services.Configure<SecurityStampValidatorOptions>(options => {
    // Tự động kiểm tra lại quyền và trạng thái tài khoản mỗi 1 phút
    options.ValidationInterval = TimeSpan.FromMinutes(1);
});
builder.Services.AddRazorPages(options => {
    options.Conventions.AddAreaPageRoute("Identity", "/Account/Login", "/Auth/Login");
    options.Conventions.AddAreaPageRoute("Identity", "/Account/Register", "/Auth/Register");
    options.Conventions.AddAreaPageRoute("Identity", "/Account/Logout", "/Auth/Logout");
    options.Conventions.AddAreaPageRoute("Identity", "/Account/AccessDenied", "/AccessDenied");
});
// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment()) {
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();
app.MapRazorPages();


using (var scope = app.Services.CreateScope()) {
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await DataSeeder.SeedData(context, userManager, roleManager);

}

app.Run();
