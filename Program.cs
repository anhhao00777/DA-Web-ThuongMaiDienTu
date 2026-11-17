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
    options.Password.RequireDigit = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 6;
    options.User.RequireUniqueEmail = true;
}).AddRoles<IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>().AddDefaultTokenProviders().AddDefaultUI();

builder.Services.ConfigureApplicationCookie(options => {
    options.LoginPath = "/Login";
    options.LogoutPath = "/Logout";
    options.AccessDeniedPath = "/Home/";
    options.SlidingExpiration = true;
    options.ExpireTimeSpan = TimeSpan.FromDays(14);
});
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


using (var scope = app.Services.CreateScope()) {
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    List<Product> products = new List<Product> {};
    for (int i = 1; i <= 100; i++) {
        products.Add(new Product {
            Name = $"Product {i}",
            Description = $"Description for Product {i}",
            ImageUrl = "https://images5.alphacoders.com/134/thumbbig-1345122.webp",
            Price = 10.99m + i,
            CategoryId = (i % 6) + 1,
            Stock = i * 2,
            CreatedAt = DateTime.Now.AddDays(-i)
        });
    }
    context.Products.AddRange(products);
    context.SaveChanges();

    await DataSeeder.SeedData(context, userManager, roleManager);

}

app.Run();
