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

                var customers = new List<User>();
            for (int i = 1; i <= 10; i++)
            {
                var customer = new User
                {
                    UserName = $"user{i}@gmail.com",
                    Email = $"user{i}@gmail.com",
                    FullName = $"Nguyễn Văn Khách {i}",
                    Phone = $"098765430{i}",
                    Address = $"Số {i}0 Lê Lợi, Phường Bến Nghé, Quận 1, TP.HCM",
                    Role = "customer",
                    EmailConfirmed = true
                };
                   
                
                var admin = new User {
                   UserName = "admin@gmail.com",
                    Email = "admin@gmail.com",
                    FullName = "Quản Trị Viên",
                    Phone = "0901234567",
                    Address = "123 Đường 3/2, Quận 10, TP.HCM",
                    Role = "admin",
                    EmailConfirmed = true
                };
                await roleManager.CreateAsync(new IdentityRole("Admin"));

                await userManager.AddToRoleAsync(customer, "Customer");
                await userManager.CreateAsync(admin, "AdminPassword1!");
                await userManager.AddToRoleAsync(admin, "Admin");

                List<Category> categories = new List<Category> {
                    new Category { Name = "Văn Học Việt Nam", Description = "Tác phẩm kinh điển và hiện đại Việt Nam" },
                    new Category { Name = "Kinh Tế - Kỹ Năng", Description = "Quản trị, tài chính và phát triển bản thân" },
                    new Category { Name = "Công Nghệ Thông Tin", Description = "Lập trình, kiến trúc phần mềm và cơ sở dữ liệu" },
                    new Category { Name = "Tâm Lý - Kỹ Năng Sống", Description = "Khám phá tâm lý học và nghệ thuật sống" },
                    new Category { Name = "Manga - Comic", Description = "Truyện tranh Nhật Bản và tiểu thuyết đồ họa" }
                };
                context.Categories.AddRange(categories);
                
                List<Product> products = new List<Product> {
                    // new Product { Name = "Isekai Novel", Description = "Description of Product 1", ImageUrl="https://images5.alphacoders.com/134/thumbbig-1345122.webp", Price = 10.99m, CategoryId = 1, Stock = 5 },
                    // new Product { Name = "Action Game", Description = "Description of Product 2", ImageUrl="https://images5.alphacoders.com/134/thumbbig-1345122.webp", Price = 19.99m, CategoryId = 2, Stock = 3 },
                    // new Product { Name = "Romance Manga", Description = "Description of Product 3", ImageUrl="https://images5.alphacoders.com/134/thumbbig-1345122.webp", Price = 5.99m, CategoryId = 3, Stock = 10 }
                    new Product { CategoryId = categories[0].Id, Name = "Dế Mèn Phiêu Lưu Ký", Author = "Tô Hoài", Publisher = "NXB Kim Đồng", Price = 50000m, Stock = 100, ImageUrl = "https://images5.alphacoders.com/134/thumbbig-1345122.webp" },
                new Product { CategoryId = categories[0].Id, Name = "Mắt Biếc", Author = "Nguyễn Nhật Ánh", Publisher = "NXB Trẻ", Price = 110000m, Stock = 85, ImageUrl = "https://images5.alphacoders.com/134/thumbbig-1345122.webp" },
                new Product { CategoryId = categories[0].Id, Name = "Tôi Thấy Hoa Vàng Trên Cỏ Xanh", Author = "Nguyễn Nhật Ánh", Publisher = "NXB Trẻ", Price = 125000m, Stock = 60, ImageUrl = "https://images5.alphacoders.com/134/thumbbig-1345122.webp" },
                new Product { CategoryId = categories[0].Id, Name = "Số Đỏ", Author = "Vũ Trọng Phụng", Publisher = "NXB Văn Học", Price = 75000m, Stock = 45, ImageUrl = "https://images5.alphacoders.com/134/thumbbig-1345122.webp" },
                new Product { CategoryId = categories[0].Id, Name = "Tắt Đèn", Author = "Ngô Tất Tố", Publisher = "NXB Văn Học", Price = 65000m, Stock = 30, ImageUrl = "https://images5.alphacoders.com/134/thumbbig-1345122.webp" },
                new Product { CategoryId = categories[0].Id, Name = "Truyện Kiều", Author = "Nguyễn Du", Publisher = "NXB Giáo Dục", Price = 90000m, Stock = 50, ImageUrl = "https://images5.alphacoders.com/134/thumbbig-1345122.webp" },

                // Danh mục 2: Kinh Tế
                new Product { CategoryId = categories[1].Id, Name = "Dạy Con Làm Giàu - Tập 1", Author = "Robert Kiyosaki", Publisher = "NXB Trẻ", Price = 95000m, Stock = 120, ImageUrl = "https://images5.alphacoders.com/134/thumbbig-1345122.webp" },
                new Product { CategoryId = categories[1].Id, Name = "Thịnh Vượng Tài Chính Tuổi 30", Author = "Go Deuk Seong", Publisher = "NXB Lao Động", Price = 105000m, Stock = 70, ImageUrl = "https://images5.alphacoders.com/134/thumbbig-1345122.webp" },
                new Product { CategoryId = categories[1].Id, Name = "Nhà Đầu Tư Thông Thái", Author = "Benjamin Graham", Publisher = "NXB Thế Giới", Price = 220000m, Stock = 40, ImageUrl = "https://images5.alphacoders.com/134/thumbbig-1345122.webp" },
                new Product { CategoryId = categories[1].Id, Name = "Tư Duy Nhanh Và Chậm", Author = "Daniel Kahneman", Publisher = "NXB Thế Giới", Price = 180000m, Stock = 55, ImageUrl = "https://images5.alphacoders.com/134/thumbbig-1345122.webp" },
                new Product { CategoryId = categories[1].Id, Name = "Quốc Gia Khởi Nghiệp", Author = "Dan Senor", Publisher = "NXB Thế Giới", Price = 140000m, Stock = 65, ImageUrl = "https://images5.alphacoders.com/134/thumbbig-1345122.webp" },
                new Product { CategoryId = categories[1].Id, Name = "Chiến Lược Đại Dương Xanh", Author = "W. Chan Kim", Publisher = "NXB Tri Thức", Price = 160000m, Stock = 35, ImageUrl = "https://images5.alphacoders.com/134/thumbbig-1345122.webp" },

                // Danh mục 3: Công Nghệ Thông Tin
                new Product { CategoryId = categories[2].Id, Name = "Clean Code - Mã Sạch", Author = "Robert C. Martin", Publisher = "NXB Lao Động", Price = 280000m, Stock = 50, ImageUrl = "https://images5.alphacoders.com/134/thumbbig-1345122.webp" },
                new Product { CategoryId = categories[2].Id, Name = "Lập Trình C# & ASP.NET Core", Author = "Phạm Văn Ất", Publisher = "NXB Thống Kê", Price = 115000m, Stock = 90, ImageUrl = "https://images5.alphacoders.com/134/thumbbig-1345122.webp" },
                new Product { CategoryId = categories[2].Id, Name = "Thiết Kế Cơ Sở Dữ Liệu SQL", Author = "Nguyễn Kim Anh", Publisher = "NXB Bách Khoa", Price = 135000m, Stock = 40, ImageUrl = "https://images5.alphacoders.com/134/thumbbig-1345122.webp" },
                new Product { CategoryId = categories[2].Id, Name = "Kiến Trúc Microservices", Author = "Sam Newman", Publisher = "NXB Thông Tin", Price = 240000m, Stock = 25, ImageUrl = "https://images5.alphacoders.com/134/thumbbig-1345122.webp" },
                new Product { CategoryId = categories[2].Id, Name = "Học Nhanh Python 3", Author = "Eric Matthes", Publisher = "NXB Dân Trí", Price = 195000m, Stock = 80, ImageUrl = "https://images5.alphacoders.com/134/thumbbig-1345122.webp" },
                new Product { CategoryId = categories[2].Id, Name = "Cấu Trúc Dữ Liệu Và Giải Thuật", Author = "Đỗ Xuân Lôi", Publisher = "NXB Giáo Dục", Price = 85000m, Stock = 100, ImageUrl = "https://images5.alphacoders.com/134/thumbbig-1345122.webp" },

                // Danh mục 4: Tâm Lý - Kỹ Năng Sống
                new Product { CategoryId = categories[3].Id, Name = "Đắc Nhân Tâm", Author = "Dale Carnegie", Publisher = "NXB Tổng Hợp TP.HCM", Price = 86000m, Stock = 200, ImageUrl = "https://images5.alphacoders.com/134/thumbbig-1345122.webp" },
                new Product { CategoryId = categories[3].Id, Name = "Quẳng Gánh Lo Đi Và Vui Sống", Author = "Dale Carnegie", Publisher = "NXB Tổng Hợp TP.HCM", Price = 92000m, Stock = 150, ImageUrl = "https://images5.alphacoders.com/134/thumbbig-1345122.webp" },
                new Product { CategoryId = categories[3].Id, Name = "Tuổi Trẻ Đáng Giá Bao Nhiêu", Author = "Rosie Nguyễn", Publisher = "NXB Hội Nhà Văn", Price = 80000m, Stock = 110, ImageUrl = "https://images5.alphacoders.com/134/thumbbig-1345122.webp" },
                new Product { CategoryId = categories[3].Id, Name = "Hiểu Về Trái Tim", Author = "Minh Niệm", Publisher = "NXB Trẻ", Price = 130000m, Stock = 95, ImageUrl = "https://images5.alphacoders.com/134/thumbbig-1345122.webp" },
                new Product { CategoryId = categories[3].Id, Name = "Hạt Giống Tâm Hồn", Author = "First News", Publisher = "NXB Tổng Hợp", Price = 48000m, Stock = 130, ImageUrl = "https://images5.alphacoders.com/134/thumbbig-1345122.webp" },
                new Product { CategoryId = categories[3].Id, Name = "Khéo Ăn Nói Sẽ Có Được Thiên Hạ", Author = "Trác Nhã", Publisher = "NXB Văn Học", Price = 110000m, Stock = 75, ImageUrl = "https://images5.alphacoders.com/134/thumbbig-1345122.webp" },

                // Danh mục 5: Manga - Comic
                new Product { CategoryId = categories[4].Id, Name = "Doraemon Tập 1", Author = "Fujiko F. Fujio", Publisher = "NXB Kim Đồng", Price = 25000m, Stock = 300, ImageUrl = "https://images5.alphacoders.com/134/thumbbig-1345122.webp" },
                new Product { CategoryId = categories[4].Id, Name = "Thám Tử Lừng Danh Conan Tập 100", Author = "Gosho Aoyama", Publisher = "NXB Kim Đồng", Price = 30000m, Stock = 250, ImageUrl = "https://images5.alphacoders.com/134/thumbbig-1345122.webp" },
                new Product { CategoryId = categories[4].Id, Name = "One Piece Tập 101", Author = "Eiichiro Oda", Publisher = "NXB Kim Đồng", Price = 30000m, Stock = 220, ImageUrl = "https://images5.alphacoders.com/134/thumbbig-1345122.webp" },
                new Product { CategoryId = categories[4].Id, Name = "Dragon Ball Tập 1", Author = "Akira Toriyama", Publisher = "NXB Kim Đồng", Price = 28000m, Stock = 180, ImageUrl = "https://images5.alphacoders.com/134/thumbbig-1345122.webp" },
                new Product { CategoryId = categories[4].Id, Name = "Thanh Gươm Diệt Quỷ Tập 1", Author = "Koyoharu Gotouge", Publisher = "NXB Kim Đồng", Price = 35000m, Stock = 160, ImageUrl = "https://images5.alphacoders.com/134/thumbbig-1345122.webp" },
                new Product { CategoryId = categories[4].Id, Name = "Jujutsu Kaisen Tập 1", Author = "Gege Akutami", Publisher = "NXB Kim Đồng", Price = 35000m, Stock = 140, ImageUrl = "https://images5.alphacoders.com/134/thumbbig-1345122.webp" }
                };
                context.Products.AddRange(products);

                await context.SaveChangesAsync();

                // 6. Seed 10 Đơn hàng mẫu nhiều trạng thái
            string[] statuses = { "pending", "processing", "shipping", "completed", "cancelled" };
            for (int i = 0; i < 10; i++)
            {
                var user = customers[i];
                var p1 = products[i * 2];
                var p2 = products[i * 2 + 1];

                var order = new Order
                {
                    UserId = user.Id,
                    CustomerName = user.FullName,
                    Phone = user.Phone ?? "0987654321",
                    Address = user.Address ?? "TP.HCM",
                    Status = statuses[i % 5],
                    TotalAmount = (p1.Price * 2) + p2.Price,
                    Note = $"Đơn hàng mẫu #{i + 1}"
                };
                context.Orders.Add(order);
                await context.SaveChangesAsync();

                context.OrderItems.AddRange(
                    new OrderItem { OrderId = order.Id, ProductId = p1.Id, Quantity = 2, Price = p1.Price },
                    new OrderItem { OrderId = order.Id, ProductId = p2.Id, Quantity = 1, Price = p2.Price }
                );
            }

                context.SaveChanges();

                Console.WriteLine("Database seeded successfully.");
            } else { Console.WriteLine("Database already seeded."); }
        }
    }
}
