using EcoWebApp.Models;
using Microsoft.AspNetCore.Identity;
namespace EcoWebApp.Data {
    public static class DataSeeder {
        public static async Task SeedData(ApplicationDbContext context, UserManager<User> userManager, RoleManager<IdentityRole> roleManager) {
            // Check if the database is created, if not, create it
            var firstUser = await userManager.FindByEmailAsync("user1@example.com");
            if (firstUser == null) {

                string[] roles = { "Admin", "User" };

                foreach (var role in roles) {
                    if (!await roleManager.RoleExistsAsync(role))
                        await roleManager.CreateAsync(new IdentityRole(role));
                }

                var user1 = new User {
                    UserName = "user1@example.com",
                    Email = "user1@example.com",
                    FullName = "John Doe",
                };
                var admin = new User {
                    UserName = "admin@gmail.com",
                    Email = "admin@gmail.com",
                    FullName = "Administrator"
                };
                await roleManager.CreateAsync(new IdentityRole("Admin"));

                await userManager.CreateAsync(user1, "Password1!");
                await userManager.CreateAsync(admin, "AdminPassword1!");
                await userManager.AddToRoleAsync(admin, "Admin");
                await userManager.AddToRoleAsync(user1, "User");

                List<Category> categories = new List<Category> {
                    new Category { Name = "Fantasy" },
                    new Category { Name = "Action" },
                    new Category { Name = "Isekai" },
                    new Category { Name = "Romance" },
                    new Category { Name = "Comedy" },
                    new Category { Name = "Drama" },
                };
                context.Categories.AddRange(categories);
                List<Product> products = new List<Product> {
                    new Product { Name = "Isekai Novel", Description = "Description of Product 1", ImageUrl="https://images5.alphacoders.com/134/thumbbig-1345122.webp", Price = 10.99m, CategoryId = 1, Stock = 5 },
                    new Product { Name = "Action Game", Description = "Description of Product 2", ImageUrl="https://images5.alphacoders.com/134/thumbbig-1345122.webp", Price = 19.99m, CategoryId = 2, Stock = 3 },
                    new Product { Name = "Romance Manga", Description = "Description of Product 3", ImageUrl="https://images5.alphacoders.com/134/thumbbig-1345122.webp", Price = 5.99m, CategoryId = 3, Stock = 10 }
                };
                context.Products.AddRange(products);


                context.SaveChanges();

                Console.WriteLine("Database seeded successfully.");
            } else { Console.WriteLine("Database already seeded."); }
        }
    }
}
