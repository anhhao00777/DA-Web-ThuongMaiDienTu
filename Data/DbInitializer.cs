using EcoWebApp.Models;

namespace EcoWebApp.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.Categories.Any()) return;

            // 1. Seed 5 Danh mục
            var categories = new Category[]
            {
                new Category { Name = "Văn Học Việt Nam", Description = "Tác phẩm kinh điển và hiện đại" },
                new Category { Name = "Kinh Tế - Kỹ Năng", Description = "Quản trị, tài chính, phát triển bản thân" },
                new Category { Name = "Công Nghệ Thông Tin", Description = "Lập trình, kiến trúc phần mềm, CSDL" },
                new Category { Name = "Tâm Lý - Kỹ Năng Sống", Description = "Khám phá tâm lý và cuộc sống" },
                new Category { Name = "Manga - Comic", Description = "Truyện tranh Nhật Bản" }
            };
            context.Categories.AddRange(categories);
            context.SaveChanges();

            // 2. Seed Users (1 Admin + 10 Khách hàng)
            var admin = new User
            {
                UserName = "admin@gmail.com",
                Email = "admin@gmail.com",
                PasswordHash = "Admin@123",
                FullName = "Quản Trị Viên",
                Phone = "0901234567",
                Role = "admin"
            };
            context.Users.Add(admin);

            var customers = new List<User>();
            for (int i = 1; i <= 10; i++)
            {
                customers.Add(new User
                {
                    UserName = $"user{i}@gmail.com",
                    Email = $"user{i}@gmail.com",
                    PasswordHash = "User@123",
                    FullName = $"Nguyễn Văn Khách {i}",
                    Phone = $"098765430{i}",
                    Address = $"Số {i}0 Lê Lợi, Quận 1, TP.HCM",
                    Role = "customer"
                });
            }
            context.Users.AddRange(customers);
            context.SaveChanges();

            // 3. Seed 30 Sách
            var products = new List<Product>
            {
                new Product { CategoryId = 1, Name = "Dế Mèn Phiêu Lưu Ký", Author = "Tô Hoài", Publisher = "NXB Kim Đồng", Price = 50000, Stock = 100 },
                new Product { CategoryId = 1, Name = "Mắt Biếc", Author = "Nguyễn Nhật Ánh", Publisher = "NXB Trẻ", Price = 110000, Stock = 85 },
                new Product { CategoryId = 1, Name = "Tôi Thấy Hoa Vàng Trên Cỏ Xanh", Author = "Nguyễn Nhật Ánh", Publisher = "NXB Trẻ", Price = 125000, Stock = 60 },
                new Product { CategoryId = 1, Name = "Số Đỏ", Author = "Vũ Trọng Phụng", Publisher = "NXB Văn Học", Price = 75000, Stock = 45 },
                new Product { CategoryId = 1, Name = "Tắt Đèn", Author = "Nô Khiếu", Publisher = "NXB Văn Học", Price = 65000, Stock = 30 },
                new Product { CategoryId = 1, Name = "Truyện Kiều", Author = "Nguyễn Du", Publisher = "NXB Giáo Dục", Price = 90000, Stock = 50 },

                new Product { CategoryId = 2, Name = "Dạy Con Làm Giàu - Tập 1", Author = "Robert Kiyosaki", Publisher = "NXB Trẻ", Price = 95000, Stock = 120 },
                new Product { CategoryId = 2, Name = "Thịnh Vượng Tài Chính Tuổi 30", Author = "Go Deuk Seong", Publisher = "NXB Lao Động", Price = 105000, Stock = 70 },
                new Product { CategoryId = 2, Name = "Nhà Đầu Tư Thông Thái", Author = "Benjamin Graham", Publisher = "NXB Thế Giới", Price = 220000, Stock = 40 },
                new Product { CategoryId = 2, Name = "Tư Duy Nhanh Và Chậm", Author = "Daniel Kahneman", Publisher = "NXB Thế Giới", Price = 180000, Stock = 55 },
                new Product { CategoryId = 2, Name = "Quốc Gia Khởi Nghiệp", Author = "Dan Senor", Publisher = "NXB Thế Giới", Price = 140000, Stock = 65 },
                new Product { CategoryId = 2, Name = "Chiến Lược Đại Dương Xanh", Author = "W. Chan Kim", Publisher = "NXB Tri Thức", Price = 160000, Stock = 35 },

                new Product { CategoryId = 3, Name = "Clean Code - Mã Sạch", Author = "Robert C. Martin", Publisher = "NXB Lao Động", Price = 280000, Stock = 50 },
                new Product { CategoryId = 3, Name = "Lập Trình C# & ASP.NET Core", Author = "Phạm Văn Ất", Publisher = "NXB Thống Kê", Price = 115000, Stock = 90 },
                new Product { CategoryId = 3, Name = "Thiết Kế Cơ Sở Dữ Liệu SQL", Author = "Nguyễn Kim Anh", Publisher = "NXB Bách Khoa", Price = 135000, Stock = 40 },
                new Product { CategoryId = 3, Name = "Kiến Trúc Microservices", Author = "Sam Newman", Publisher = "NXB Thông Tin", Price = 240000, Stock = 25 },
                new Product { CategoryId = 3, Name = "Học Nhanh Python 3", Author = "Eric Matthes", Publisher = "NXB Dân Trí", Price = 195000, Stock = 80 },
                new Product { CategoryId = 3, Name = "Cấu Trúc Dữ Liệu Và Giải Thuật", Author = "Đỗ Xuân Lôi", Publisher = "NXB Giáo Dục", Price = 85000, Stock = 100 },

                new Product { CategoryId = 4, Name = "Đắc Nhân Tâm", Author = "Dale Carnegie", Publisher = "NXB Tổng Hợp TP.HCM", Price = 86000, Stock = 200 },
                new Product { CategoryId = 4, Name = "Quẳng Gánh Lo Đi Và Vui Sống", Author = "Dale Carnegie", Publisher = "NXB Tổng Hợp TP.HCM", Price = 92000, Stock = 150 },
                new Product { CategoryId = 4, Name = "Tuổi Trẻ Đáng Giá Bao Nhiêu", Author = "Rosie Nguyễn", Publisher = "NXB Hội Nhà Văn", Price = 80000, Stock = 110 },
                new Product { CategoryId = 4, Name = "Hiểu Về Trái Tim", Author = "Minh Niệm", Publisher = "NXB Trẻ", Price = 130000, Stock = 95 },
                new Product { CategoryId = 4, Name = "Hạt Giống Tâm Hồn", Author = "First News", Publisher = "NXB Tổng Hợp", Price = 48000, Stock = 130 },
                new Product { CategoryId = 4, Name = "Khéo Ăn Nói Sẽ Có Được Thiên Hạ", Author = "Trác Nhã", Publisher = "NXB Văn Học", Price = 110000, Stock = 75 },

                new Product { CategoryId = 5, Name = "Doraemon Tập 1", Author = "Fujiko F. Fujio", Publisher = "NXB Kim Đồng", Price = 25000, Stock = 300 },
                new Product { CategoryId = 5, Name = "Thám Tử Lừng Danh Conan Tập 100", Author = "Gosho Aoyama", Publisher = "NXB Kim Đồng", Price = 30000, Stock = 250 },
                new Product { CategoryId = 5, Name = "One Piece Tập 101", Author = "Eiichiro Oda", Publisher = "NXB Kim Đồng", Price = 30000, Stock = 220 },
                new Product { CategoryId = 5, Name = "Dragon Ball Tập 1", Author = "Akira Toriyama", Publisher = "NXB Kim Đồng", Price = 28000, Stock = 180 },
                new Product { CategoryId = 5, Name = "Thanh Gươm Diệt Quỷ Tập 1", Author = "Koyoharu Gotouge", Publisher = "NXB Kim Đồng", Price = 35000, Stock = 160 },
                new Product { CategoryId = 5, Name = "Jujutsu Kaisen Tập 1", Author = "Gege Akutami", Publisher = "NXB Kim Đồng", Price = 35000, Stock = 140 }
            };
            context.Products.AddRange(products);
            context.SaveChanges();

            // 4. Seed 10 Đơn hàng mẫu
            string[] statuses = { "pending", "processing", "shipping", "completed", "cancelled" };
            for (int i = 0; i < 10; i++)
            {
                var user = customers[i];
                var p1 = products[i * 2];
                var p2 = products[i * 2 + 1];

                var order = new Order
                {
                    UserId = user.Id, // Ép đúng int Id
                    CustomerName = user.FullName,
                    Phone = user.Phone ?? "0987654321",
                    Address = user.Address ?? "TP.HCM",
                    Status = statuses[i % 5],
                    TotalAmount = (p1.Price * 2) + p2.Price,
                    Note = $"Đơn hàng mẫu #{i + 1}"
                };
                context.Orders.Add(order);
                context.SaveChanges();

                context.OrderItems.AddRange(
                    new OrderItem { OrderId = order.Id, ProductId = p1.Id, Quantity = 2, Price = p1.Price },
                    new OrderItem { OrderId = order.Id, ProductId = p2.Id, Quantity = 1, Price = p2.Price }
                );
            }
            context.SaveChanges();
        }
    }
}