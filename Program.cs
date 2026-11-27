using EcoWebApp.Data;
using EcoWebApp.Models;
using Google.Apis.Auth.AspNetCore3;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Globalization;


var builder = WebApplication.CreateBuilder(args);

// Đăng ký ApplicationDbContext vào DI Container với Scope mặc định là Scoped
// Điều này báo cho ứng dụng biết: Mỗi khi có request cần DbContext, hãy tạo 1 instance kết nối tới SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Connection")));


///
/// Sub Identity Service
builder.Services.AddIdentity<User, IdentityRole>(options => {
    options.SignIn.RequireConfirmedAccount = false; //  email
    options.Password.RequireDigit = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 8;
    options.User.RequireUniqueEmail = true;
}).AddRoles<IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders().AddDefaultUI();

///
/// Config Login
builder.Services.ConfigureApplicationCookie(options => {
    options.LoginPath = "/Auth/Login";
    options.LogoutPath = "/Auth/Logout";
    options.AccessDeniedPath = "/Home/";
    options.SlidingExpiration = true;
    options.ExpireTimeSpan = TimeSpan.FromDays(14);
});


///
/// Login with Google - Optional
string GoogleClientId = builder.Configuration["Authentication:Google:ClientId"] ?? "";
if (!GoogleClientId.IsNullOrEmpty()) {
    builder.Services.AddAuthentication(o => {
        o.DefaultChallengeScheme = GoogleOpenIdConnectDefaults.AuthenticationScheme;
        o.DefaultForbidScheme = GoogleOpenIdConnectDefaults.AuthenticationScheme;
        o.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    }).AddCookie(options => {
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    }).AddGoogleOpenIdConnect(googleOptions =>
    {
        googleOptions.ClientId = builder.Configuration["Authentication:Google:ClientId"];
        googleOptions.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"];

        googleOptions.NonceCookie.SameSite = SameSiteMode.None;
        googleOptions.NonceCookie.SecurePolicy = CookieSecurePolicy.Always;
        googleOptions.CorrelationCookie.SameSite = SameSiteMode.None;
        googleOptions.CorrelationCookie.SecurePolicy = CookieSecurePolicy.Always;

    });
}
///
///

/// Register Razor Pages with custom routes for Identity pages
/// /Identity/Account/Login => /Auth/Login
builder.Services.AddRazorPages(options => {
    options.Conventions.AddAreaPageRoute("Identity", "/Account/Login", "/Auth/Login");
    options.Conventions.AddAreaPageRoute("Identity", "/Account/Register", "/Auth/Register");
    options.Conventions.AddAreaPageRoute("Identity", "/Account/Logout", "/Auth/Logout");
});

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment()) {
    Console.WriteLine("[Info] - Use ExceptionHandler");
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

/// 
app.UseHttpsRedirection();
app.UseStaticFiles();
//
var cultureInfo = new CultureInfo("vi-VN");
cultureInfo.NumberFormat.CurrencySymbol = "VNĐ";
cultureInfo.NumberFormat.NumberGroupSeparator = " ";
cultureInfo.NumberFormat.NumberDecimalDigits = 0;
CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

// Map area routes for Admin controllers
app.MapAreaControllerRoute(
    name: "adminArea",
    areaName: "Admin",
    pattern: "Admin/{controller=Dashboard}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.MapRazorPages();

app.UseStatusCodePagesWithReExecute("/Home/NotFoundPage");
///
/// Seed data
using (var scope = app.Services.CreateScope()) {
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();


    await DataSeeder.SeedData(context, userManager, roleManager);

    // ~126 products
    await DataSeeder.SeedManyProduct(context);

    //random order
    //await DataSeeder.SeedRandomUsersAndOrders(context, userManager, roleManager, 10, 3);
}

app.Run();
