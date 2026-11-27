using EcoWebApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EcoWebApp.Data
{
    public static class DataSeeder
    {
        public static async Task SeedData(
            ApplicationDbContext context,
            UserManager<User> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            // 1. Tạo Roles
            string[] roles = { "Admin", "User" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 2. Tạo tài khoản Admin (nếu chưa có)
            var admin = await userManager.FindByEmailAsync("admin@gmail.com");
            if (admin == null)
            {
                admin = new User
                {
                    UserName = "admin@gmail.com",
                    Email = "admin@gmail.com",
                    FullName = "Quản Trị Viên",
                    Phone = "0901234567",
                    Address = "123 Nguyễn Văn Cừ, Quận 5, TP.HCM",
                    EmailConfirmed = true,
                    IsActive = true,
                    IsDeleted = false,
                    CreatedAt = DateTime.Now.AddDays(-30)
                };
                await userManager.CreateAsync(admin, "AdminPassword1!");
                await userManager.AddToRoleAsync(admin, "Admin");
            }

            // 3. Tạo 5 Khách hàng mẫu (bỏ qua nếu đã tồn tại từ lần chạy trước)
            var customerTemplates = new List<User>
            {
                new User { UserName = "user1@example.com", Email = "user1@example.com", FullName = "Nguyễn Minh Anh", Phone = "0912345671", Address = "45 Lê Lợi, Quận 1, TP.HCM", EmailConfirmed = true, IsActive = true, CreatedAt = DateTime.Now.AddDays(-20) },
                new User { UserName = "user2@example.com", Email = "user2@example.com", FullName = "Trần Hoàng Nam", Phone = "0912345672", Address = "78 Hai Bà Trưng, Quận 3, TP.HCM", EmailConfirmed = true, IsActive = true, CreatedAt = DateTime.Now.AddDays(-18) },
                new User { UserName = "user3@example.com", Email = "user3@example.com", FullName = "Lê Thị Thu Hà", Phone = "0912345673", Address = "12 Võ Văn Tần, Quận 3, TP.HCM", EmailConfirmed = true, IsActive = true, CreatedAt = DateTime.Now.AddDays(-15) },
                new User { UserName = "user4@example.com", Email = "user4@example.com", FullName = "Phạm Quốc Bảo", Phone = "0912345674", Address = "90 Điện Biên Phủ, Bình Thạnh, TP.HCM", EmailConfirmed = true, IsActive = true, CreatedAt = DateTime.Now.AddDays(-10) },
                new User { UserName = "user5@example.com", Email = "user5@example.com", FullName = "Vũ Ngọc Lan", Phone = "0912345675", Address = "34 Cách Mạng Tháng 8, Quận 10, TP.HCM", EmailConfirmed = true, IsActive = true, CreatedAt = DateTime.Now.AddDays(-7) }
            };

            var customers = new List<User>();
            foreach (var item in customerTemplates)
            {
                var existingUser = await userManager.FindByEmailAsync(item.Email!);
                if (existingUser == null)
                {
                    await userManager.CreateAsync(item, "Password1!");
                    await userManager.AddToRoleAsync(item, "User");
                    customers.Add(item);
                }
                else
                {
                    customers.Add(existingUser);
                }
            }

            // 4. Seed Danh mục, Sách, Đơn hàng & Giỏ hàng nếu chưa có
            if (await context.Categories.IgnoreQueryFilters().AnyAsync())
            {
                Console.WriteLine("Database already seeded.");
                return;
            }

            var categories = new List<Category>
            {
                new Category { Name = "Văn Học & Tiểu Thuyết", Description = "Tiểu thuyết kinh điển, văn học hiện đại trong và ngoài nước", CreatedAt = DateTime.Now.AddDays(-25) },
                new Category { Name = "Kinh Tế & Khởi Nghiệp", Description = "Quản trị kinh doanh, đầu tư tài chính và tư duy khởi nghiệp", CreatedAt = DateTime.Now.AddDays(-25) },
                new Category { Name = "Công Nghệ Thông Tin", Description = "Lập trình, kiến trúc phần mềm và khoa học máy tính", CreatedAt = DateTime.Now.AddDays(-25) },
                new Category { Name = "Tâm Lý & Kỹ Năng Sống", Description = "Phát triển bản thân, thói quen hiệu quả và tâm lý học", CreatedAt = DateTime.Now.AddDays(-25) },
                new Category { Name = "Manga & Light Novel", Description = "Truyện tranh Nhật Bản và tiểu thuyết minh họa nổi tiếng", CreatedAt = DateTime.Now.AddDays(-25) },
                new Category { Name = "Sách Thiếu Nhi", Description = "Truyện cổ tích, khoa học khám phá dành cho thiếu nhi", CreatedAt = DateTime.Now.AddDays(-25) }
            };
            context.Categories.AddRange(categories);
            await context.SaveChangesAsync();

            var products = new List<Product>
            {
                // Danh mục 1: Văn Học & Tiểu Thuyết
                new Product
                {
                    CategoryId = categories[0].Id,
                    Name = "Nhà Giả Kim (The Alchemist)",
                    Author = "Paulo Coelho",
                    Publisher = "NXB Hội Nhà Văn",
                    Description = "Hành trình phiêu lưu đi tìm kho báu và lẽ sống của chàng chăn cừu Santiago qua sa mạc Sahara.",
                    Price = 79000m,
                    Stock = 120,
                    ImageUrl = "https://covers.openlibrary.org/b/isbn/9780061122415-L.jpg",
                    IsActive = true
                },
                new Product
                {
                    CategoryId = categories[0].Id,
                    Name = "Tội Ác Và Hình Phạt",
                    Author = "Fyodor Dostoevsky",
                    Publisher = "NXB Văn Học",
                    Description = "Kiệt tác văn học Nga khai thác sâu sắc tâm lý giằng xé giữa tội lỗi, lương tâm và sự cứu rỗi.",
                    Price = 165000m,
                    Stock = 45,
                    ImageUrl = "https://covers.openlibrary.org/b/isbn/9780140449136-L.jpg",
                    IsActive = true
                },
                new Product
                {
                    CategoryId = categories[0].Id,
                    Name = "Harry Potter Và Hòn Đá Phù Thủy",
                    Author = "J.K. Rowling",
                    Publisher = "NXB Trẻ",
                    Description = "Tập mở đầu thế giới phù thủy kỳ diệu tại trường Hogwarts của cậu bé Harry Potter.",
                    Price = 150000m,
                    Stock = 95,
                    ImageUrl = "https://covers.openlibrary.org/b/isbn/9780439708180-L.jpg",
                    IsActive = true
                },

                // Danh mục 2: Kinh Tế & Khởi Nghiệp
                new Product
                {
                    CategoryId = categories[1].Id,
                    Name = "Dạy Con Làm Giàu - Tập 1",
                    Author = "Robert T. Kiyosaki",
                    Publisher = "NXB Trẻ",
                    Description = "Bài học vỡ lòng về tư duy tài chính cá nhân, phân biệt tài sản và tiêu sản.",
                    Price = 95000m,
                    Stock = 150,
                    ImageUrl = "https://covers.openlibrary.org/b/isbn/9780446677455-L.jpg",
                    IsActive = true
                },
                new Product
                {
                    CategoryId = categories[1].Id,
                    Name = "Khởi Nghiệp Tinh Gọn (The Lean Startup)",
                    Author = "Eric Ries",
                    Publisher = "NXB Thế Giới",
                    Description = "Phương pháp xây dựng sản phẩm khả dụng tối thiểu (MVP) và tối ưu hóa mô hình kinh doanh.",
                    Price = 145000m,
                    Stock = 60,
                    ImageUrl = "https://covers.openlibrary.org/b/isbn/9780307887894-L.jpg",
                    IsActive = true
                },
                new Product
                {
                    CategoryId = categories[1].Id,
                    Name = "Tư Duy Nhanh Và Chậm",
                    Author = "Daniel Kahneman",
                    Publisher = "NXB Thế Giới",
                    Description = "Khám phá hai hệ thống tư duy chi phối mọi quyết định kinh tế và đời sống của con người.",
                    Price = 189000m,
                    Stock = 75,
                    ImageUrl = "https://covers.openlibrary.org/b/isbn/9780374533557-L.jpg",
                    IsActive = true
                },

                // Danh mục 3: Công Nghệ Thông Tin
                new Product
                {
                    CategoryId = categories[2].Id,
                    Name = "Clean Code - Mã Sạch Và Con Đường Trở Thành Lập Trình Viên Giỏi",
                    Author = "Robert C. Martin",
                    Publisher = "NXB Lao Động",
                    Description = "Cẩm nang viết mã nguồn dễ đọc, dễ bảo trì và chuẩn mực trong kỹ thuật phần mềm.",
                    Price = 285000m,
                    Stock = 80,
                    ImageUrl = "https://covers.openlibrary.org/b/isbn/9780132350884-L.jpg",
                    IsActive = true
                },
                new Product
                {
                    CategoryId = categories[2].Id,
                    Name = "The Pragmatic Programmer - Lập Trình Viên Thực Dụng",
                    Author = "Andrew Hunt & David Thomas",
                    Publisher = "NXB Thông Tin & Truyền Thông",
                    Description = "Những nguyên tắc thực chiến giúp lập trình viên nâng cao tư duy thiết kế và làm chủ công nghệ.",
                    Price = 260000m,
                    Stock = 50,
                    ImageUrl = "https://covers.openlibrary.org/b/isbn/9780201616224-L.jpg",
                    IsActive = true
                },
                new Product
                {
                    CategoryId = categories[2].Id,
                    Name = "JavaScript: The Good Parts",
                    Author = "Douglas Crockford",
                    Publisher = "O'Reilly Media",
                    Description = "Tổng hợp những tinh hoa cốt lõi và cách tránh các bẫy phổ biến khi lập trình JavaScript.",
                    Price = 210000m,
                    Stock = 40,
                    ImageUrl = "https://covers.openlibrary.org/b/isbn/9780596517748-L.jpg",
                    IsActive = true
                },

                // Danh mục 4: Tâm Lý & Kỹ Năng Sống
                new Product
                {
                    CategoryId = categories[3].Id,
                    Name = "Đắc Nhân Tâm",
                    Author = "Dale Carnegie",
                    Publisher = "NXB Tổng Hợp TP.HCM",
                    Description = "Nghệ thuật thu phục lòng người và giao tiếp ứng xử hiệu quả trong công việc lẫn cuộc sống.",
                    Price = 86000m,
                    Stock = 200,
                    ImageUrl = "https://covers.openlibrary.org/b/isbn/9780671027032-L.jpg",
                    IsActive = true
                },
                new Product
                {
                    CategoryId = categories[3].Id,
                    Name = "Thay Đổi Tí Hon Hiệu Quả Bất Ngờ (Atomic Habits)",
                    Author = "James Clear",
                    Publisher = "NXB Thế Giới",
                    Description = "Lộ trình xây dựng thói quen tốt và loại bỏ thói quen xấu thông qua những cải tiến 1% mỗi ngày.",
                    Price = 135000m,
                    Stock = 140,
                    ImageUrl = "https://covers.openlibrary.org/b/isbn/9780735211292-L.jpg",
                    IsActive = true
                },
                new Product
                {
                    CategoryId = categories[3].Id,
                    Name = "Sapiens: Lược Sử Loài Người",
                    Author = "Yuval Noah Harari",
                    Publisher = "NXB Tri Thức",
                    Description = "Bức tranh toàn cảnh về hành trình tiến hóa của loài người từ thời tiền sử đến kỷ nguyên hiện đại.",
                    Price = 195000m,
                    Stock = 90,
                    ImageUrl = "https://covers.openlibrary.org/b/isbn/9780062316097-L.jpg",
                    IsActive = true
                },

                // Danh mục 5: Manga & Light Novel
                new Product
                {
                    CategoryId = categories[4].Id,
                    Name = "One Piece - Đảo Hải Tặc Tập 1",
                    Author = "Eiichiro Oda",
                    Publisher = "NXB Kim Đồng",
                    Description = "Khởi đầu chuyến hải trình truy tìm kho báu vĩ đại One Piece của cậu bé mũ rơm Luffy.",
                    Price = 30000m,
                    Stock = 250,
                    ImageUrl = "https://covers.openlibrary.org/b/isbn/9781569319017-L.jpg",
                    IsActive = true
                },
                new Product
                {
                    CategoryId = categories[4].Id,
                    Name = "Naruto Tập 1",
                    Author = "Masashi Kishimoto",
                    Publisher = "NXB Kim Đồng",
                    Description = "Câu chuyện về cậu bé ninja Uzumaki Naruto mang trong mình Cửu Vĩ Hồ và ước mơ trở thành Hokage.",
                    Price = 30000m,
                    Stock = 210,
                    ImageUrl = "https://covers.openlibrary.org/b/isbn/9781421501680-L.jpg",
                    IsActive = true
                },
                new Product
                {
                    CategoryId = categories[4].Id,
                    Name = "Thanh Gươm Diệt Quỷ (Demon Slayer) Tập 1",
                    Author = "Koyoharu Gotouge",
                    Publisher = "NXB Kim Đồng",
                    Description = "Hành trình trở thành kiếm sĩ diệt quỷ của Tanjiro để tìm cách hóa giải lời nguyền cho em gái Nezuko.",
                    Price = 35000m,
                    Stock = 180,
                    ImageUrl = "https://covers.openlibrary.org/b/isbn/9781974700523-L.jpg",
                    IsActive = true
                },

                // Danh mục 6: Sách Thiếu Nhi
                new Product
                {
                    CategoryId = categories[5].Id,
                    Name = "Hoàng Tử Bé (The Little Prince)",
                    Author = "Antoine de Saint-Exupéry",
                    Publisher = "NXB Kim Đồng",
                    Description = "Câu chuyện triết lý nhẹ nhàng đầy chất thơ dành cho thiếu nhi và cả những người từng là trẻ con.",
                    Price = 68000m,
                    Stock = 160,
                    ImageUrl = "https://covers.openlibrary.org/b/isbn/9780156012195-L.jpg",
                    IsActive = true
                },
                new Product
                {
                    CategoryId = categories[5].Id,
                    Name = "Học Viện Siêu Anh Hùng Tập 1",
                    Author = "Kohei Horikoshi",
                    Publisher = "NXB Kim Đồng",
                    Description = "Cậu bé vô năng Midoriya Izuku nỗ lực theo đuổi ước mơ trở thành anh hùng số 1.",
                    Price = 32000m,
                    Stock = 130,
                    ImageUrl = "https://covers.openlibrary.org/b/isbn/9781421585642-L.jpg",
                    IsActive = true
                },
                new Product
                {
                    CategoryId = categories[5].Id,
                    Name = "Thiền Tâm Sơ Tâm (Zen Mind)",
                    Author = "Shunryu Suzuki",
                    Publisher = "NXB Phương Đông",
                    Description = "Những bài giảng giản dị giúp nuôi dưỡng sự tĩnh tại và chánh niệm trong cuộc sống.",
                    Price = 88000m,
                    Stock = 65,
                    ImageUrl = "https://covers.openlibrary.org/b/isbn/9780385472579-L.jpg",
                    IsActive = true
                }
            };
            context.Products.AddRange(products);
            await context.SaveChangesAsync();

            // 5. Seed 10 Đơn hàng mẫu với đầy đủ 4 trạng thái chuẩn Enum (kiểu byte)
            byte[] statuses =
            {
                (byte)OrderStatus.Pending,
                (byte)OrderStatus.Shipping,
                (byte)OrderStatus.Completed,
                (byte)OrderStatus.Cancelled
            };

            string[] notes =
            {
                "Giao giờ hành chính giúp mình nhé.",
                "Gọi điện trước khi giao hàng 15 phút.",
                "Bọc chống sốc kỹ giúp mình vì mua làm quà tặng.",
                "Giao tại cổng bảo vệ tòa nhà.",
                "Khách đặt nhầm tựa sách nên yêu cầu hủy đơn."
            };

            for (int i = 0; i < 10; i++)
            {
                var customer = customers[i % customers.Count];
                var book1 = products[(i * 2) % products.Count];
                var book2 = products[(i * 2 + 1) % products.Count];
                int qty1 = (i % 2) + 1;
                int qty2 = 1;

                var orderTime = DateTime.UtcNow.AddDays(-(10 - i));

                var order = new Order
                {
                    UserId = customer.Id,
                    CustomerName = customer.FullName,
                    Phone = customer.Phone ?? "0912345678",
                    Address = customer.Address ?? "Quận 1, TP.HCM",
                    Note = notes[i % notes.Length],
                    Status = statuses[i % statuses.Length],
                    TotalAmount = (book1.Price * qty1) + (book2.Price * qty2),
                    CreatedAt = orderTime
                };
                context.Orders.Add(order);
                await context.SaveChangesAsync();

                context.OrderItems.AddRange(
                    new OrderItem
                    {
                        OrderId = order.Id,
                        ProductId = book1.Id,
                        Quantity = qty1,
                        Price = book1.Price,
                        CreatedAt = orderTime
                    },
                    new OrderItem
                    {
                        OrderId = order.Id,
                        ProductId = book2.Id,
                        Quantity = qty2,
                        Price = book2.Price,
                        CreatedAt = orderTime
                    }
                );
            }

            // 6. Seed sẵn 2 sản phẩm trong giỏ hàng của user1 để tiện demo
            context.CartItems.AddRange(
                new CartItem { UserId = customers[0].Id, ProductId = products[0].Id, Quantity = 1, CreatedAt = DateTime.Now },
                new CartItem { UserId = customers[0].Id, ProductId = products[6].Id, Quantity = 2, CreatedAt = DateTime.Now }
            );

            await context.SaveChangesAsync();
            Console.WriteLine("Database seeded successfully.");
        }

        /// <summary>
        /// Cẩn thận với data lớn
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public static async Task SeedManyProduct(ApplicationDbContext context) {

            // Mẫu:  https://docln.sbs/the-loai/action?truyendich=1&dangtienhanh=1&tamngung=1&hoanthanh=1&sapxep=topthang
            var check = await context.Products.FirstOrDefaultAsync(p => p.Name == "Quỷ Bí Chi Chủ");
            if (check != null) return;
            // Siêu Seeder
            var products = new List<Product> { new() { CategoryId = 5, Name = @"Quỷ Bí Chi Chủ", Author = @"(seed)", Publisher = @"(none)", Description = @"Trong cơn thủy triều của hơi nước và máy móc, kẻ nào có thể chạm tới sự phi phàm? Trong màn sương mù của lịch sử cùng hắc ám, là tiếng ai thì thầm bên tai? Ta tỉnh lại từ trong quỷ bí, mở mắt nhìn thế...", Price = 86204, Stock = 86, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s27852-b97e6f4d-2853-48a6-98cc-aab5e7ecdd72.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Chuyển sinh thành lính quèn vô danh trong con Utsuge đậm chất huyền ảo Nhật Bản, nhưng xung quanh toàn mấy đứa con gái nguy hiểm khiến tôi có linh cảm chẳng lành", Author = @"(seed)", Publisher = @"(none)", Description = @"Có vẻ cậu đã được chuyển sinh thành mob trong một game fantasy kiểu Nhật Bản.", Price = 88213, Stock = 71, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s15136-3140d0af-d8ba-4dd7-b888-ec34a491ac8a.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Tôi Vẫn Phải Đi Làm Dù Bị Vứt Vào Động Creepypasta!", Author = @"(seed)", Publisher = @"(none)", Description = @"Hình ảnh trên là một cái quảng cáo của bộ truyện giả tưởng hiện đại mà tôi yêu thích. Thành ra, tôi đã dành hẳn một ngày nghỉ quý giá để đọc nó.Rồi cũng vào ngày hôm đó, tôi lại xuyên không thành nhân...", Price = 80048, Stock = 0, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s20009-458cd231-ba95-40c3-a832-6fde81812594.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Người Vợ Thực Vật, Xin Đừng Nghe Trộm Tiếng Lòng Của Tôi Nữa!", Author = @"(seed)", Publisher = @"(none)", Description = @"Thuần ái 1v1 + siêu ngọt + mèo con + aura farming cực gắt(Nhân vật chính của truyện là nam, bên dưới chỉ là tóm tắt qua POV của nữ chính)Tên tôi là Elune.Vì thức tỉnh con đường siêu phàm bậc cao mang...", Price = 87966, Stock = 96, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s27117-db0ac7f7-8020-491c-9070-603b3a4a96d1.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Dị Giới Dân Chủ", Author = @"(seed)", Publisher = @"(none)", Description = @"Trong một thế giới nơi có đến 40% nhân loại thức tỉnh [Năng lực], khi ma thú cùng các hầm ngục xuất hiện ở khắp mọi nơi, 'Mạo hiểm giả' nghiễm nhiên trở thành cái nghề hái ra tiền bậc nhất.Sasha, thủ...", Price = 82227, Stock = 1, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s26619-c11f5050-3889-4385-88b0-bf94dc3e8e38.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Phu Khuân Vác Của Tổ Đội Kỳ Lạ", Author = @"(seed)", Publisher = @"(none)", Description = @"Một Dũng sĩ hệ Mesugaki, một Cung thủ nghiện rượu, một Tinh linh sư mắc chứng bạo dâm nghiêm trọng, một Thánh nữ thích phô bày cơ thể, một Đạo tặc mắc chứng trầm cảm... Và cuối cùng chỉ là một Phu khu...", Price = 79099, Stock = 78, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s29462-a3a55b73-26df-4dbd-ad77-bbb16cbfecca.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Vĩnh Thoái Hiệp Sĩ", Author = @"(seed)", Publisher = @"(none)", Description = @"Dù đó có thể là giấc mơ hao mòn, nhàu nát hay phai mờ.Vẫn kiên cường, không hề gục ngã.Mỗi ngày lặp lại, vẫn lao về phía ánh sáng của ngày mai.Trở thành Hiệp Sĩ – Kiêu hùng và Rực rỡ.---o0o---'Ngươi đ...", Price = 82353, Stock = 2, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s21180-b1ceb606-ff21-421b-8a5e-088ed491613e.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Quái Nhân Của Thành Phố Mê Cung", Author = @"(seed)", Publisher = @"(none)", Description = @"Khắp người tôi chằng chịt vết thương, ngay cả mắt trái cũng đã mất. Để giành giật sự sống, tôi điên cuồng cắn xé rồi nuốt thịt lũ sói...“Đây... chẳng phải mắt của sói dire sao...?”Trong hốc mắt trái t...", Price = 85642, Stock = 89, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s28959-2b86e920-05ed-4137-a4db-42a25406b813.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Diễn Đàn Bóc Phốt Tại Dị Giới", Author = @"(seed)", Publisher = @"(none)", Description = @"[Ẩn danh: SỐC!!! KINH HOÀNG!!! CẢ NƯỚC CHẤN ĐỘNG!!! Hoàng đế đáng kính thực ra là một thằng lolicon biến thái???]ㄴ(Ẩn danh): Nặng nha chatㄴ(Ẩn danh): Tày rồi (mặt-cam-cắn-móng-tay.jpg)ㄴ(Ẩn danh): K...", Price = 81958, Stock = 42, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s28611-e38cb97d-c67f-49cd-a39a-afd2a048ef59.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Throne of Magical Arcana", Author = @"(seed)", Publisher = @"(none)", Description = @"'Đây là một tác phẩm science fiction được khoác lên lớp vỏ ngoài fantasy' - Mực Thích Lặn Nước....'Một ngôi sao rơi xuống mang đến hỗn loạn. Ngai vàng của vận mệnh đã mất chủ. Kẻ vô thần bước đi giữa...", Price = 83383, Stock = 94, ImageUrl = @"https://i.hako.vip/lightnovel/covers/s16466-6c945c81-0712-4380-9d67-2384a0c17e61-m.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Mushoku Tensei - Isekai Ittara Honki Dasu", Author = @"(seed)", Publisher = @"(none)", Description = @"Một otaku vô công rồi nghề 34 tuổi bị đuổi ra khỏi nhà bởi chính gia đình của mình. Nhận ra cuộc đời của bản thân đã lâm vào ngõ cụt cũng như là sự rác rưởi, vô dụng của bản thân; anh ta ước rằng phải...", Price = 80130, Stock = 7, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s139-92bd7bc1-6a29-4c01-99ce-723be2c8cc2a.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Chuyển Sinh Thành Trừ Tà Sư Với Nỗ Lực Vô Song", Author = @"(seed)", Publisher = @"(none)", Description = @"Không Huyết Thống, Không Tài Năng, Nhưng Tôi Nỗ Lực Trở Thành Trừ Tà Sư Mạnh Nhất!Đang hóng gió sau buổi tập gym, thì đột nhiên bị một anh trai xiên que vãng lai cho một vé tiễn đưa sang thế giới khác...", Price = 79575, Stock = 54, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s28729-4e63e8a4-56ea-4e9b-b7bf-c8a99a5ae249.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Hệ Thống Buộc Nhầm Người, Vai Phụ Bị Ép Làm Kịch Bản Nhân Vật Chính", Author = @"(seed)", Publisher = @"(none)", Description = @"Xuyên không đến giới tu tiên mười tám năm, hệ thống đến muộn rốt cuộc cũng đột nhiên xuất hiện!Long Đào hưng phấn chờ đợi, nhưng thứ hắn nhận được không phải là đãi ngộ của nhân vật chính, mà là...“Tr...", Price = 86137, Stock = 57, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s27334-3643cf10-ea5c-4c17-8325-b49c145cd935.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Shangri-La Frontier", Author = @"(seed)", Publisher = @"(none)", Description = @"Theo ước tính, nếu tồn tại 100 game thánh thì cũng có đến 1000 game rác.Bug, lỗi, texture vỡ nát, kịch bản đầy mâu thuẫn... Tất thảy những thứ đó khiến cho nhứng người chơi không khỏi chán nản và từ b...", Price = 80373, Stock = 75, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s20733-57b71ea0-32b0-4bbb-af79-ed59569ad328.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Thoát Khỏi Khách Sạn Bí Ẩn", Author = @"(seed)", Publisher = @"(none)", Description = @"Khi Han Kain tỉnh lại, cậu và vài người khác đang ở một khách sạn bí ẩn với những luật lệ và mục tiêu khác nhau.", Price = 85333, Stock = 45, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s19792-77594e2c-94db-4479-a26d-0be07f104fc4.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Sách Tôi Viết Không Phải Sổ Tử Thần", Author = @"(seed)", Publisher = @"(none)", Description = @"Năm 1930, tôi trở thành nhà văn trinh thám có sách bán chạy nhất nước Anh.Nghe thì oai đấy, nhưng tôi chẳng vui nổi.Thứ nhất, sách là tôi chép của người khác.Thứ hai, tôi hết ý tưởng rồi.Thứ ba, kể từ...", Price = 87811, Stock = 70, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s29536-0be5edfc-1ad6-4f03-aa4f-0fa0ed6e0744.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Trở Thành Gánh Nặng Của Tổ Đội Vô Lương Tâm", Author = @"(seed)", Publisher = @"(none)", Description = @"Hì hì! Không đi đâu được đâu!", Price = 80032, Stock = 20, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s29067-516a6715-79a0-470b-87b3-418a5bc1de44.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Tôi Bị Hiểu Lầm Là Cao Thủ Đeo Mặt Nạ", Author = @"(seed)", Publisher = @"(none)", Description = @"Tôi xuyên không vào một con game rác có đủ mọi thể loại bug. Thế quái nào mấy cái bug tôi hay lạm dụng lúc cày game lại có thể lôi ra xài y nguyên ở ngoài đời thực.'Ngài...! Rốt cuộc ngài vừa làm cách...", Price = 86672, Stock = 60, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s26190-0e654869-7eb8-4db1-bd24-49d73ff4dd81.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Nhặt được ma đạo thư viết bởi Ngoại thần", Author = @"(seed)", Publisher = @"(none)", Description = @"Một quyển ma đạo thư được viết bởi Ngoại thần đã xuất hiện ở nhà tôi.Nhưng mà quyển ma đạo thư này thích tôi nhiều quá rồi.", Price = 88545, Stock = 95, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s25121-3a075876-3f18-475e-85b8-5ba17db95f23.webp", IsActive = true }, new() { CategoryId = 5, Name = @"RE:Yandere", Author = @"(seed)", Publisher = @"(none)", Description = @"Lâm Trạch phát hiện mình có năng lực 'Quay ngược cái chết'! Nhưng điều này có phải là may mắn hay không thì không biết được. Nếu cái chết là hồi kết của sự s...", Price = 81267, Stock = 41, ImageUrl = @"https://i.hako.vip/lightnovel/covers/s10793-0e73a258-348b-4177-b9bd-a842c002d817-m.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Thiếu gia phản diện sao có thể là thánh nữ chứ?", Author = @"(seed)", Publisher = @"(none)", Description = @"Với cả sự rụt rè lẫn khao khát, Winnie đã lấy hết dũng khí để tỏ tình với cô bạn thanh mai trúc mã của mình, nàng công chúa của vương quốc, giữa chốn đông người, để rồi bị cự tuyệt một cách phũ phàng....", Price = 79368, Stock = 30, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s26893-53fb8c20-fb5c-49d7-b9d0-71d948662278.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Tensei shitara doragon no tamago datta ~ saikyō igai mezasane ~e ~", Author = @"(seed)", Publisher = @"(none)", Description = @"Tôi tỉnh đậy ở một khu rừng vô danh trong hình dạng một quả trứng.", Price = 87920, Stock = 25, ImageUrl = @"https://i.hako.vip/lightnovel/covers/s447-f0a304f0-7ce4-4255-ad00-7b8a701614b6-m.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Cẩm Nang Speedrun Của Cô Phù Thủy", Author = @"(seed)", Publisher = @"(none)", Description = @"Trong năm thứ ba sống ở thế giới Steampunk này, Ciel đã có được khả năng mô phỏng cả quá khứ lẫn tương lai.Những mô phỏng ấy biến thành một trò chơi, nơi cô có thể hành động không chút ràng buộc, và s...", Price = 79605, Stock = 59, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s28360-e76dbb12-aa20-4ce1-900c-02ec28444d12.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Đám Nhóc Tôi Nuôi Đều Trở Thành Thợ Săn Cấp S", Author = @"(seed)", Publisher = @"(none)", Description = @"Mười năm trước, tôi từng chăm sóc một đám nhóc con.Ấy vậy mà sau ngần ấy năm gặp lại, đứa nào đứa nấy đều đã trở thành thợ săn cấp S?……Trong khi tôi vẫn chỉ là thợ săn cấp F.", Price = 81141, Stock = 47, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s29520-436ed031-4af7-414f-83b2-c504c261b90b.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Sống sót với tư cách nhân viên văn phòng ở Cục quản thúc quái vật", Author = @"(seed)", Publisher = @"(none)", Description = @"Một thế giới tràn ngập những dị thường, quái vật và siêu nhân, và một cơ quan quản thúc chúng.", Price = 85840, Stock = 43, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s20598-f8bc1b7a-38f0-49f3-a017-938b56412b2c.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Võ Lâm Máu M", Author = @"(seed)", Publisher = @"(none)", Description = @"'Dùng đống dụng cụ mà ngươi có, giải tỏa tâm ma cho ta đi.''...Mấy cái này, là đồ chơi SM mà.'", Price = 80697, Stock = 56, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s24858-995acf20-40fc-4595-bbec-03726d183991.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"[Blue Archive] Nơi Mọi Thù Hận Bắt Đầu", Author = @"(seed)", Publisher = @"(none)", Description = @"Một ngày nọ, một lời nguyền đã giáng xuống Sensei. Đối với các học sinh, 'Sensei' đã trở thành kẻ thù, và anh rơi vào tình cảnh mất đi tất cả mọi thứ chỉ sau một đêm.Thế nhưng, anh không hề oán hận cá...", Price = 79358, Stock = 28, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s29122-354262b7-a046-451c-bf91-c07e6e0d8522.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Rebuild World", Author = @"(seed)", Publisher = @"(none)", Description = @"Đỉnh cao của nền văn minh nhân loại đã sụp đổ, để lại phía sau chỉ là những tàn tích đổ nát. Xã hội và khoa học giờ đây chật vật tái thiết, lần mò trong bóng tối để tìm lại những mảnh vụn tri thức từ...", Price = 85675, Stock = 13, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s12957-e4d60f21-4107-492a-b30a-27f5c3b4542b.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Min-Maxing My TRPG Build In Another World", Author = @"(seed)", Publisher = @"(none)", Description = @"Được ủy thác khi trút hơi thở cuối cùng để cứu lấy một thế giới đang lâm nguy, một fan cuồng nhiệt của dòng game TRPG đã tái sinh thành một cậu bé nông dân khiêm tốn và nắm giữ trong tay cuốn sách quy...", Price = 87767, Stock = 28, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s28497-d8d1485d-fa18-4b7c-87d6-13c57af287d6.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Tensei Shitara Kendeshita", Author = @"(seed)", Publisher = @"(none)", Description = @"Khi nhận ra thì ... tôi đang ở 1 thế giới khác. Tôi đã trở thành 1 thanh kiếm, Dafuq? Chuyện gì thế này? Chỗ tôi tỉnh dậy sao lại toàn quái vật thế này. Tôi liền bay đi kiếm ngay 1 cộng sự cho mình (t...", Price = 83420, Stock = 46, ImageUrl = @"https://i.hako.vip/lightnovel/covers/s787-8ae84f4f-4cc8-4acd-914d-72682df9e28e-m.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Gã Giáo Sư Vô Lại Của Học Viện", Author = @"(seed)", Publisher = @"(none)", Description = @"Tôi đã quay lưng với gia tộc.Ngay cả người yêu cũng bị kẻ khác cướp mất.Cuộc đời thảm hại của tôi rồi sẽ trôi về đâu?", Price = 81059, Stock = 41, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s28753-3206e409-b3ab-4f38-8482-5ddf11d9fdfd.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Infinite Dendrogram", Author = @"(seed)", Publisher = @"(none)", Description = @"Năm 2043, Infinite Dendrogram — tựa game VRMMO dạng Full-Dive thành công đầu tiên trên thế giới — chính thức được phát hành.Hệ thống <Embryo> tiến hóa năng lực một cách độc nhất tùy thuộc vào hà...", Price = 85609, Stock = 6, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s25111-f59db332-59ab-46ea-add4-0ce2ccba0c75.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Võ Lâm Ám Ảnh", Author = @"(seed)", Publisher = @"(none)", Description = @"Người trong giới võ lâm đều ám ảnh với tôi.......Theo một ý nghĩa hơi khác thường một chút.", Price = 85771, Stock = 45, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s29442-03f5f1b4-5ea1-4f73-a1c6-6acdad07aa2e.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Tôi trở thành Em Trai của Nữ Chính trong một tác phẩm Romance Fantasy", Author = @"(seed)", Publisher = @"(none)", Description = @"Tôi đã định sẽ có một cuộc sống bình thường tại học viện.Giá mà tôi đừng làm thủ khoa thì tốt biết bao....Haiz, giờ thì hết cứu rồi.'Tránh xa cô ấy ra, ngay lập tức!''Tại sao chứ?''Vì cô ấy là nữ thần...", Price = 81705, Stock = 97, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s29048-1951b2aa-64fd-4ad4-82fe-846f166e2c89.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Trở thành bạn thuở nhỏ của phản diện", Author = @"(seed)", Publisher = @"(none)", Description = @"⟨hối hận - ám ảnh - harem - thợ săn - fantasy hiện đại⟩Ai cũng có một kế hoạch nghe có vẻ hợp lý—cho đến khi mọi việc thực sự xảy ra.", Price = 81133, Stock = 19, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s29267-4a9d959a-9e89-41c6-89a2-ffd178aa1900.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Nhân vật chính trong truyện lãng mạn kỳ ảo chỉ thích mình tôi", Author = @"(seed)", Publisher = @"(none)", Description = @"Quý cô sa cơ Marigold, cho đến khi em hạnh phúc.", Price = 87918, Stock = 64, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s24127-e8b1570b-b8f3-4a74-8bc1-dd9d73bcc545.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Death March kara Hajimaru Isekai Kyusoukyoku", Author = @"(seed)", Publisher = @"(none)", Description = @"Suzuki, một lập trình viên trưởng thành, đang làm việc và ngủ thức dậy đột nhiên chú ý rằng cậu bị ném vào thế giới khác khi đang mặc một bộ quần áo bình thường ở cấp độ 1. Cậu đạt được cấp độ cao và...", Price = 83957, Stock = 83, ImageUrl = @"https://i.hako.vip/lightnovel/covers/s219-9647c1a2-8244-4747-a9d0-018dda2341cf-m.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Arifureta Shokugyou de Sekai Saikyou", Author = @"(seed)", Publisher = @"(none)", Description = @"Một nhân vật được xem là vô dụng như Nagumo Hajime sẽ không thể ngờ rằng có một ngày cùng cả lớp được triệu hồi sang một thế giới khác, mang trong mình 'Thiên chức' nhất định nhằm giải cứu Loài người...", Price = 84210, Stock = 25, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s767-7e5fde0b-9538-415e-a919-ea45f073d9ff.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Magical★Explorer (LN)", Author = @"(seed)", Publisher = @"(none)", Description = @"Sau khi được tái sinh vào tựa game khiêu dâm huyền thoại 'Magical★Explorer', chàng trai của chúng ta nhanh chóng nhận ra mình chỉ được nhét làm nhân vật phụ xui xẻo thay vì nhân vật chính sát gái của...", Price = 86444, Stock = 58, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s17010-3667c066-13a0-4fc0-a1c2-a56ee8ff23f5.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Quý Tộc Phản Diện Mạnh Nhất Học Viện", Author = @"(seed)", Publisher = @"(none)", Description = @"Weiss Vincent.Một tên quý tộc phản diện súc vật đồi bại, sở hữu thái độ kiêu ngạo cùng bản chất độc ác tận xương tủy... đùng một cái, tôi nhận ra mình đã đầu thai thành hắn!!Gã rác rưởi lười nhác, vô...", Price = 83363, Stock = 11, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s26990-81062011-98b7-43e8-9d61-c55c6c98d61c.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Tôi Đã Nuôi Dưỡng Dũng Sĩ Vô Lại Quá Tốt", Author = @"(seed)", Publisher = @"(none)", Description = @"Để ngăn chặn sự diệt vong, tôi phải trở về quá khứ và cải tạo dũng sĩ, nhân vật chính của thế giới này.“Thế nên, xin hãy chỉ cho tôi cách làm sao để quyến rũ cô ta đi.”[Có chết ta cũng không muốn.]......", Price = 85062, Stock = 13, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s26233-49769c38-088f-408a-bc99-2757cd0a689b.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Let This Grieving Soul Retire ! Woe is the Weakling Who Leads the Strongest Party", Author = @"(seed)", Publisher = @"(none)", Description = @"Đây là Webnovel nha.【Nội dung câu chuyện】Cùng làm thợ săn kho báu nào!Mục tiêu chỉ có một: Trở thành anh hùng mạnh nhất thế giới!Xưa kia, có 6 người đã thề hứa như vậy với nhau. Duy chỉ có một chàng...", Price = 83580, Stock = 18, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s25599-55f0d8c5-d724-443d-972a-3d28822bf5dd.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Nageki no Bourei wa Intai Shitai - Saijiyaku Hanta ni Yoru Saikiyou Patei Ikusei Jutsu", Author = @"(seed)", Publisher = @"(none)", Description = @"Tồn tại trên khắp thế giới là những Relic <<Thánh tích>> với quyền năng đặc biệt.", Price = 85361, Stock = 98, ImageUrl = @"https://i.hako.vip/lightnovel/covers/s8997-8ba5cd32-6188-4c38-93f1-2f43719f907c-m.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Tôi trở thành Gigachad mà các phản diện ám ảnh", Author = @"(seed)", Publisher = @"(none)", Description = @"Tôi đã xuyên không vào một thế giới dark fantasy, nơi mà cái kết duy nhất của câu chuyện chỉ có sự diệt vong.Để ngăn chặn tận thế, cách duy nhất là cảm hóa những kẻ phản diện mang đến sự hủy diệt - ng...", Price = 86596, Stock = 49, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s25726-9d055fc5-f26f-4f34-8404-44a2afd319e4.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Nô Lệ Bóng Tối (Bản Hoàn Thiện Từ Ngữ)", Author = @"(seed)", Publisher = @"(none)", Description = @"Lớn lên trong cảnh nghèo khó, Sunny chưa bao giờ kỳ vọng điều gì tốt đẹp từ cuộc sống.Tuy nhiên, ngay cả cậu cũng không ngờ rằng mình lại được lựa chọn bởi Thần Chú Ác Mộng và trở thành một trong nhữn...", Price = 79298, Stock = 31, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s25336-534f6353-bca9-4fc7-a06c-e31bc1ffdffe.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Maou Gakuin no Futekigousha ~Shijou Saikyou no Maou no Shiso, Tensei shite Shison tachi no Gakkou e Kayou~", Author = @"(seed)", Publisher = @"(none)", Description = @"Sau một thời gian dài đối địch với con người, tinh linh và cả những vị thần, trải qua vô vàn trận chiến và xung đột, Quỷ vương Arnos đã trở nên chán ngấy và mệt mỏi với tất cả những điều đó, và bắt đầ...", Price = 82273, Stock = 12, ImageUrl = @"https://i.hako.vip/lightnovel/covers/s3601-9a25c91a-ffda-4826-9b55-361cb909f9bc-m.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Cậu chàng cô độc vô tâm ~Hôm nay cũng miễn cưỡng đến trường~", Author = @"(seed)", Publisher = @"(none)", Description = @"Mamiya Kento, một nam sinh cao trung đang trải qua những ngày tháng cô độc và tẻ nhạt. Cậu là kẻ đứng dưới đáy cùng của lớp, một người đã từ bỏ mọi thứ sau một biến cố nọ.Hôm nay, cậu vẫn tiếp tục cuộ...", Price = 85608, Stock = 67, ImageUrl = @"https://docln.sbs/img/nocover.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Arafoo Kenja No Isekai Seikatsu Nikki", Author = @"(seed)", Publisher = @"(none)", Description = @"Ông chú trung niên chết đi với vị thế top player trong game, kẻ đã hạ gục boss cuối Evil God.", Price = 86707, Stock = 61, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s3838-91fa8e0b-ae2c-4921-ae8e-2fecdc33dfc8.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Zettai ni Hatarakitakunai Dungeon Master ga Damin wo Musaboru made", Author = @"(seed)", Publisher = @"(none)", Description = @"'Tôi không muốn làm gì hết.'", Price = 83243, Stock = 69, ImageUrl = @"https://i.hako.vip/lightnovel/covers/s429-dd429e0a-7ff4-4407-8158-9b66fddff5e4-m.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Hoạ Sĩ Vẽ Hầm Ngục", Author = @"(seed)", Publisher = @"(none)", Description = @"Thế giới sau Đại Thảm Họa — thảm họa đã làm biến đổi toàn bộ Trái Đất.Seo Ji O, nhân vật chính vốn là một giáo viên mỹ thuật, bất ngờ thiệt mạng trong một vụ hỏa hoạn.Thế nhưng sau khi chết, anh lại b...", Price = 88817, Stock = 81, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s27649-a9846cbb-4eb7-4f0b-a493-0b9ebbcbb29b.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Kuma Kuma Kuma Bear", Author = @"(seed)", Publisher = @"(none)", Description = @"Yuna, một cô gái 15 tuổi bắt đầu chơi trò chơi định dạng VRMMO đầu tiên trên thế giới.", Price = 86000, Stock = 80, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s1879-58ea2bd4-50aa-49aa-837e-5769479a35d7.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Rokujouma no Shinryakusha!?", Author = @"(seed)", Publisher = @"(none)", Description = @"Thanh niên nghiêm túc Satomi Koutarou vì không muốn ăn bám bố, quyết định ra ngoài tự lập cánh sinh. Tưởng rằng may mắn khi vớ được căn phòng 106 với giá rẻ như bèo 5k ¥ ~ 975k VND/tháng, nhưng số đời...", Price = 81612, Stock = 58, ImageUrl = @"https://i.hako.vip/lightnovel/covers/s247-026aa447-dee9-4a17-8531-917405c76de6-m.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Tensei Shitara Slime datta ken", Author = @"(seed)", Publisher = @"(none)", Description = @"Một thanh niên ( 37 tuổi vẫn còn tem) bị đâm bởi tên cướp đang trên đường tháo chạy sau khi cứu (kouhai) đồng nghiệp lẫn người tình của anh ta sang hai bên. Khi anh ấy nằm sấp mặt chờ chết, máu c...", Price = 88523, Stock = 62, ImageUrl = @"https://i.hako.vip/lightnovel/covers/s424-f8ee7ddd-d0d0-4f67-bb13-33667bbeb90d-m.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Hội chứng muốn sống bình an tại dị giới", Author = @"(seed)", Publisher = @"(none)", Description = @"Vào lúc tỉnh lại thì nhân vật chính đã bị bỏ rơi ở giữa một ngọn núi tại dị giới.", Price = 81491, Stock = 23, ImageUrl = @"https://i.hako.vip/lightnovel/covers/s11662-6590b799-1478-47e9-bc97-e031f2c7894d-m.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Cái gì? Họ không bị thôi miên sao???", Author = @"(seed)", Publisher = @"(none)", Description = @"Hệ thống báo cho Cố Thừa Ngân biết rằng thôi miên là phương pháp hiệu quả tuyệt đối. Và quả thực là vậy; ngay cả vị công chúa nổi tiếng lạnh lùng và kiêu ngạo cũng biến thành một con cừu ngoan ngoãn n...", Price = 88470, Stock = 54, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s27456-4efcaf06-eac7-4717-9781-74dd86f23e5e.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Breakthrough with the Forbidden Master", Author = @"(seed)", Publisher = @"(none)", Description = @"“So với thời chúng ta, thế hệ bây giờ chả đáng tin chút nào” họ bảo, “Thêm nữa, Chẳng phải nó là con trai của anh hùng sao?” nghe thật phiền phức.", Price = 82160, Stock = 74, ImageUrl = @"https://i.hako.vip/lightnovel/covers/s7015-6401f25d-b5cb-4f58-bf5e-09ea9dc07ce3-m.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Không Có Tiền, Phải Đi Làm Ma Pháp Thiếu Nữ", Author = @"(seed)", Publisher = @"(none)", Description = @"Tôi tên là Lâm Vũ, nam, 26 tuổi, đã lăn lộn làm nghề tự do được 5 năm.Người ta thường nói sống là phải có ước mơ. Ước mơ của tôi đơn giản lắm: Ở biệt thự, lái xe sang, bên cạnh có mỹ nữ vây quanh. Như...", Price = 87128, Stock = 26, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s24601-801a2974-42d1-472c-979e-282630b2934a.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Kuro no Maou", Author = @"(seed)", Publisher = @"(none)", Description = @"Kurono Mao là một nam sinh trung học thường lo lắng về ánh mắt sắc bén luôn khiến người khác khó chịu  của mình. Dù không có bạn gái, anh vẫn có những người bạn tốt và tận hưởng cuộc sống học đường mộ...", Price = 80191, Stock = 47, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s18737-9d1af132-f719-40f9-9d87-3d838f273c35.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Không Được Tước Bỏ Nhân Quyền Của Tôi", Author = @"(seed)", Publisher = @"(none)", Description = @"“Cô ấy vốn dĩ đã là ác ma, làm sao có chuyện sau khi gặp một con người như tôi mới bị dạy hư được chứ? Đám nhà phê bình lúc nào cũng thêu dệt bằng mấy lời hoang đường cả.”Năm 1798, trong một buổi phỏn...", Price = 84198, Stock = 4, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s29254-b840839c-a964-49a0-80f1-562698d3d744.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Chẳng phải chiến thuật mạnh nhất của Kỹ năng phân thân là Tấn công tự bạo sao?", Author = @"(seed)", Publisher = @"(none)", Description = @"Giả sử, cậu thực hiện điều đó ngay trước mặt một nữ chính không hề hay biết sự tình.Dù đã chuyển sinh sang dị giới, cậu vẫn phải trải qua những ngày tháng bị bóc lột thậm tệ như một nô lệ.Chẳng thể họ...", Price = 88936, Stock = 5, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s27231-38dd4f54-c880-4abe-a28a-26682085d3dc.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Tôi trở thành người đứng thứ 2 trong tiểu thuyết RoFan", Author = @"(seed)", Publisher = @"(none)", Description = @"Tôi chỉ được dặn là hãy đi theo một người duy nhất.Nhưng hóa ra đó là người mạnh nhất thế giới.", Price = 80810, Stock = 69, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s25149-3a970099-5dd1-45c2-abe2-15ce868d6dec.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Dũng Giả Goblin Và Nữ Tu Dồn Nén Dục Vọng", Author = @"(seed)", Publisher = @"(none)", Description = @"Giết goblin sẽ giúp con người trở nên mạnh hơn, nhưng cái giá phải trả là mỗi khi màn đêm buông xuống, họ sẽ biến thành dã thú.Blanc từng nghĩ cuộc đời bi thảm của mình với tư cách một Dũng Giả sẽ kết...", Price = 88516, Stock = 17, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s29495-eabc6fe7-c654-48f5-94b3-afcc47301b6d.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Trở Thành Bác Sĩ Tâm Lý Bị Các Thợ Săn Ám Ảnh", Author = @"(seed)", Publisher = @"(none)", Description = @"Tuyệt đối không được coi bệnh nhân là đối tượng yêu đương.Tôi cũng đã được dạy bảo như thế.'Tôi đến rồi đây!''…….''Bác sĩ?''…….''Trả lời tôi đi.'Thế nhưng, ngay từ đầu, việc có yêu hay không...Vốn dĩ...", Price = 83925, Stock = 75, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s25125-27377916-01e3-4e34-a01d-dafb84547c75.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Let This Grieving Soul Retire ! Woe is the Weakling Who Leads the Strongest Party", Author = @"(seed)", Publisher = @"(none)", Description = @"Tồn tại trên khắp thế giới là những《Thánh tích》với quyền năng đặc biệt.", Price = 84416, Stock = 59, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s19632-5e4c6fc5-e2a8-44ad-a76d-432323fbda05.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Ankoku kishi monogatari~Yuusha wo taosu tameni Maou ni Shoukansaremashita~", Author = @"(seed)", Publisher = @"(none)", Description = @"Đây là huyền thoại về anh main được triệu hồi qua thế giới khác để bảo vệ ma vương khỏi anh hùng.", Price = 83849, Stock = 17, ImageUrl = @"https://1.bp.blogspot.com/-jsg56dTB53k/W1wc_p_s_aI/AAAAAAABdOQ/32a5iUJULiwmuxDtz2xqjwrl2BsL1dxxgCHMYCw/w215/default.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Anh Hùng Chiến Tranh Trong Game NTR Muốn Chết", Author = @"(seed)", Publisher = @"(none)", Description = @"Cuộc sống chẳng mấy dễ chịu.", Price = 85813, Stock = 77, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s28333-329ca333-7e4a-45f4-9c6d-3013e298a419.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Nữ Chính Đã Cướp Mất Năng Lực Hồi Quy Của Tôi", Author = @"(seed)", Publisher = @"(none)", Description = @"Tôi đã dốc trọn mười năm cuộc đời mình, chỉ để chuyên tâm vào việc hồi quy.", Price = 85047, Stock = 80, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s23863-e949541d-5c25-419f-8668-122345dfa4d0.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Thiếu Gia Yếu Đuối Trong Tiểu Thuyết Romance Fantasy Không Còn Cam Chịu Nữa", Author = @"(seed)", Publisher = @"(none)", Description = @"Tôi là gã công tử yếu đuối bị NTR mất vị hôn thê.NTR hay không thì kệ mọe đi đã tính sau, trước hết phải cứu thế giới đã.Vậy mà bằng cách ảo ma nào đó, tôi lại cưa đổ luôn nữ chính của bộ truyện.", Price = 86191, Stock = 49, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s27891-db17cecb-d7bd-4e3f-bd0a-e4a9c8f69a5a.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Tôi Trở Thành Nhà Khoa Học Khiến Các Ma Cà Rồng Phát Cuồng", Author = @"(seed)", Publisher = @"(none)", Description = @"Đám ma cà rồng lão làng đã hoàn toàn phát điên.Chúng còn phải bán máu cho lũ ma cà rồng mới vào nghề, dựa vào quyền lực mà ngồi mát ăn bát vàng.Ấy thế mà một con ma cà rồng thông minh nào đó lại tạo r...", Price = 84415, Stock = 77, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s29505-36a55ecf-f425-46d7-a7a6-1c7446777b89.webp", IsActive = true }, new() { CategoryId = 5, Name = @"In no jitsury okusha ni naritakute!", Author = @"(seed)", Publisher = @"(none)", Description = @"Như bao người ngưỡng mộ những anh hùng khi còn nhỏ, nhân vật chính của chúng ta lại ngưỡng mộ những con người trong bóng tối. Sau khi giấu đi khả năng thật sự và sống 1 cuộc đời tầm thường của 1 thườn...", Price = 83641, Stock = 86, ImageUrl = @"https://i.hako.vip/lightnovel/covers/s3569-4f9d3270-6d42-4301-8ad7-761e917fc3b6-m.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Chuyển Sinh Thành Quý Tộc Mang Đầy Tham Vọng!", Author = @"(seed)", Publisher = @"(none)", Description = @"Sau khi bỏ mạng trong một vụ tai nạn, Takahashi Osamu đã chuyển sinh thành Isaac thuộc gia tộc Hầu tước Wellrod, với ký ức từ kiếp trước vẫn còn vẹn nguyên.Thế nhưng, nơi đó lại chính là thế giới tron...", Price = 82516, Stock = 84, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s27674-83257729-7d48-497b-b91f-fc35756a1c11.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Bị Vứt Bỏ Như Một Con Chó Hoang Trong Thế Giới Fantasy", Author = @"(seed)", Publisher = @"(none)", Description = @"Tôi sẽ không dừng lại cho tới khi đạt được Happy End.", Price = 88484, Stock = 53, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s28423-94a69756-fa62-4673-9818-b4d0be4abbe2.webp", IsActive = true }, new() { CategoryId = 5, Name = @"The Novel 's Extra", Author = @"(seed)", Publisher = @"(none)", Description = @"Khi thức dậy, Kim Hajin nhận ra mình đang ở một thế giới quen thuộc, nhưng trong một cơ thể lạ hoắc.", Price = 83678, Stock = 10, ImageUrl = @"https://i.hako.vip/lightnovel/covers/s3311-0d40daef-0249-43f0-a004-22ea021d49b4-m.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Ta Rõ Ràng Là Thằng Tóc Vàng, Sao Các Nàng Lại Gọi Ta Là Đồng Minh Của Chính Nghĩa?", Author = @"(seed)", Publisher = @"(none)", Description = @"Tóc vàng giả: Ngầu!Tóc vàng thật: Toang!Xuyên vào thế giới của một cuốn tiểu thuyết lấy nữ chính làm trung tâm, hoàng tử Kaser lại xui xẻo trở thành nhân vật duy nhất đảm nhiệm vai trò thằng tóc vàng...", Price = 83650, Stock = 40, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s28094-cbd0f072-0ccd-4a2b-8309-d6072d53ecbb.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Mười Ba Thử Luyện Của Pháp Sư Dối Trá", Author = @"(seed)", Publisher = @"(none)", Description = @"【90% đời sống học đường là hài kịch tình yêu, 10% còn lại là truyền kỳ anh hùng!】1. Mặt dày giả mạo hậu duệ tiên nhân2. Khiến tổ chức tà ác được một phen kinh hồn bạt vía3. Để lộ thần tính giữa ban...", Price = 88258, Stock = 98, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s27699-d4340fd0-990e-4c54-8add-4650a06ae1df.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Childhood Friend of the Zenith", Author = @"(seed)", Publisher = @"(none)", Description = @"Gu Yangcheon đã phạm phải nhiều tội ác tày trời khi phụng sự Thiên Ma. Nhưng giờ đây Thiên Ma đã chết, Yangcheon trở thành tù nhân của Thần Kiếm Wi Seol-Ah, nữ chính người đã tiêu diệt chủ nhân của an...", Price = 87826, Stock = 37, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s18973-41f6e304-1072-4fad-83f7-67b4f98d170d.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Thợ Rèn Trượng Phép Của Thế Giới Đổ Nát", Author = @"(seed)", Publisher = @"(none)", Description = @"Oori Kenji, một gã đàn ông trước giờ chỉ biết sống nhờ vào đôi tay khéo léo của mình, và điều đó chẳng hề thay đổi ngay cả khi nền văn minh sụp đổ.Vào một ngày định mệnh, loạt thiên thạch ma thuật đổ...", Price = 85653, Stock = 42, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s29341-f3be5f01-6d62-4cf3-999c-536c713ccffb.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Trở Thành Trùm Cuối Của Nữ Chính", Author = @"(seed)", Publisher = @"(none)", Description = @"“Hãy biến mất khỏi cuộc đời tôi, Agape.”Tôi bị người con gái mình yêu thương nhất ruồng bỏ.Chỉ vì tôi yếu đuối.", Price = 85262, Stock = 83, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s28617-fdc3c922-3ded-4374-938f-a46a9588faad.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Gì cơ? Các nàng đều thực sự tồn tại?", Author = @"(seed)", Publisher = @"(none)", Description = @"(Nam chính có tính cách dịu dàng, rộng lượng, tam quan đúng đắn, không thích vui lòng bỏ qua)Linh khí trên Lam Tinh khôi phục, thế giới xảy ra biến đổi lớn.Trần Giang tình cờ trói định với đạo cụ thần...", Price = 86833, Stock = 77, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s25854-c41405b5-94f9-468d-8fc5-f6a37b563a12.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Kiếm Chúc Đại Hoang", Author = @"(seed)", Publisher = @"(none)", Description = @"(Tác phẩm mới của lão Mực, tác giả của Quỷ Bí Chi Chủ và Ảo Thuật Thần Tọa)“Chúc Long: Ăn vào có thể khai mở Hỗn Độn, soi thấu Cửu Âm, nắm giữ ngày đêm, luân chuyển bốn mùa, hô phong hoán vũ.”“Tương L...", Price = 79646, Stock = 20, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s28616-93f29475-17bb-4d38-b42b-7890e043a5ad.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Nàng Hầu Gái Hoàn Hảo Và Chàng Anh Hùng Phế Vật", Author = @"(seed)", Publisher = @"(none)", Description = @"“Sil, lấy anh nhé?”“Cho phép em từ chối.”“Sao thế?! Em bảo em thích anh cơ mà?”“Anh thử nghĩ lại đi, em vẫn thích làm hầu gái hơn làm vợ. Cưới nhau rồi thì anh còn thuê em làm gì nữa? Đến lúc ấy mà vẫ...", Price = 88848, Stock = 81, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s29546-d700ab1d-0f6d-4ed7-83c8-ee2730569e0e.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Đến Thế Giới Mới Với Smartphone", Author = @"(seed)", Publisher = @"(none)", Description = @"Chết oan vì một sai sót của Thượng Đế, nhân vật chính bắt đầu cuộc đời thứ hai tại thế giới khác. Hành trang của cậu là một cơ thể đã được Thượng Đế cường hóa toàn diện cùng chiếc điện thoại thông min...", Price = 86256, Stock = 57, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s29461-03fc0745-4010-4669-815c-4053f07964c3.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Tôi Bị Hiểu Nhầm Là Một Giáo Sư Thiên Tài", Author = @"(seed)", Publisher = @"(none)", Description = @"Tôi đã định chạy trốn khỏi học viện, vậy mà tại sao tôi lại đang nhận bằng khen vì là tấm gương cho các giáo viên thế?", Price = 79719, Stock = 64, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s25153-494ed9db-72b1-4268-a9f1-ad6559caa607.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Overlord", Author = @"(seed)", Publisher = @"(none)", Description = @"Câu chuyện bắt đầu trong những giây phút cuối tại tại Yggdrasil, một game online đình đám sắp phải đóng cửa. Nhân vật chính Momonga của chúng ta quyết định ở lại đến tận những phút cuối cùng với trò c...", Price = 85894, Stock = 31, ImageUrl = @"https://i.hako.vip/lightnovel/covers/s253-2e5b9953-dbdb-41b1-8a98-cf27c12a11b4-m.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Đứa Nào Cạy Mất Nút Thoát Game Của Ta Rồi!", Author = @"(seed)", Publisher = @"(none)", Description = @"(TLDR: Game cho chó chơi thì chó còn ị vào)Vốn chỉ định tạo một cái tài khoản ở chế độ khó cao nhất, cố mở ra một cái linh căn tốt một chút, sau đó đem bán tài khoản để kiếm chút tiền.Thế quái nào ta...", Price = 80765, Stock = 13, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s27767-e93a0596-c3bb-41cf-9fa4-240b20477d2d.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Ma Pháp Thiếu Nữ Hệ Vật Lý Cấp S Tuyệt Đối Không Khuất Phục Trước Cái Ác", Author = @"(seed)", Publisher = @"(none)", Description = @"“Đùa gì thế, Đông Phương Thừa ta đây đường đường là nam nhi cao bảy thước, sao có thể làm Ma Pháp Thiếu Nữ!”", Price = 87315, Stock = 64, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s22834-78a1ee5f-09f9-4b0a-b817-6150553486be.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Seichou cheat de nan demo dekiru you ni nattaga, mushoku dake wa yamerarenai youdesu", Author = @"(seed)", Publisher = @"(none)", Description = @"Tôi, Ichinosuke, đi xin việc không thành hơn 100 lần liên tiếp.", Price = 85475, Stock = 83, ImageUrl = @"https://1.bp.blogspot.com/-7iWZ7W1vPc4/WQ8VcWRuZXI/AAAAAAAAQko/BpWZc59OmaYGsAx_BySwJzoE7pOhrkqggCHM/w215/default.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Nhà Giả Kim Tinh Anh: Làm Lại Cuộc Đời Ở Chốn Biên Cương", Author = @"(seed)", Publisher = @"(none)", Description = @"Zieg, một người sống tại kinh đô, kiếp trước từng là một nhân viên văn phòng theo đuổi con đường trở thành giới tinh hoa. Thế nhưng, vì bị một kẻ thua cuộc trong cuộc chiến thăng tiến căm hận, anh ta...", Price = 87055, Stock = 22, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s21673-ed949e19-dc75-4c15-8302-81d1fc0b56b5.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Arifureta Shokugyou de Sekai Saikyou", Author = @"(seed)", Publisher = @"(none)", Description = @"Một nhân vật được xem là vô dụng như Nagumo Hajime sẽ không thể ngờ rằng có một ngày cùng cả lớp được triệu hồi sang một thế giới khác, mang trong mình 'Thiên chức' nhất định nhằm giải cứu Loài người...", Price = 83611, Stock = 97, ImageUrl = @"https://4.bp.blogspot.com/-JVqPzrSQWRs/WVc0Z8f4AfI/AAAAAAAAdPk/2eZfK0WNeiY1t1febQv__JSsXzH1h4ErQCHMYCw/w215/default.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Shinchou Yuusha: Kono Yuusha ga Ore Tueee Kuse ni Shinchou Sugiru", Author = @"(seed)", Publisher = @"(none)", Description = @"Phần tiếp theo sau khi anime kết thúc.", Price = 83403, Stock = 31, ImageUrl = @"https://i.hako.vip/lightnovel/covers/s6273-e7f9d2b9-8556-43ac-9238-5421c64a9dfb-m.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Rõ Ràng Tôi Chỉ Là Kẻ Số Hai Thôi Mà?", Author = @"(seed)", Publisher = @"(none)", Description = @"Sinh ra làm đàn ông, ai mà chẳng từng một lần mơ trở thành trùm cuối.Thế nhưng, đến khi nhận ra mình đã chuyển sinh vào một thế giới nơi tồn tại nhân vật chính của truyện hiểu lầm, tôi mới hiểu rằng n...", Price = 79390, Stock = 1, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s28968-6d36648f-ec1e-4050-b67d-713c2164cf1d.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Labyrinth Exploration 101", Author = @"(seed)", Publisher = @"(none)", Description = @"[ Chào mừng nhân vật Seol Ha-woon! ][ Thời gian còn lại của bạn: 30 ngày. ]'Rất vui được gặp mọi người. Tôi là Seol Ha-woon, Pháp sư xuất thân từ UDT.''Hy vọng các bạn sẽ bình chọn cho tôi.'", Price = 80774, Stock = 44, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s26029-90dc94cf-b52a-4f2a-a49e-afb3327b2fe2.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Tôi trở thành tên phản diện mắt híp trong game", Author = @"(seed)", Publisher = @"(none)", Description = @"Tôi xuyên không thành trùm cuối, người sẽ phản bội tất cả mọi người ở cuối truyện.", Price = 85324, Stock = 26, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s23415-a4163d16-6892-453d-91ad-31908a04e428.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Little Tyrant Doesn’t Want to Meet with a Bad End", Author = @"(seed)", Publisher = @"(none)", Description = @"Khoảnh khắc tên tiểu bạo chúa của giới quý tộc, Roel Ascart nhìn thấy đứa em gái kế của mình, cậu đã khôi phục ký ức. Cậu nhận ra mình hiện đang ở trong thế giới của một gal game mà bản thân từng chơi...", Price = 81516, Stock = 43, ImageUrl = @"https://i.hako.vip/lightnovel/covers/s11085-648b2647-832f-4fac-88ff-9b71f061175f-m.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Nữ Đế Bạo Chúa Muốn Chiếm Hữu Tôi", Author = @"(seed)", Publisher = @"(none)", Description = @"Nữ đế không chịu cách chức tôi.", Price = 86644, Stock = 54, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s24519-feaab87c-544f-4d26-bf3c-77bc93580c7e.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Năng Lực Của Tôi Là Điều Khiển Cơ Thể Ma Pháp Thiếu Nữ?", Author = @"(seed)", Publisher = @"(none)", Description = @"Trong thế giới song song ngập tràn tuyệt vọng này, ai ai cũng thức tỉnh đủ loại năng lực để cứu rỗi nhân loại.Có kẻ hóa thân thành Ultraman, trở thành những sinh mệnh của ánh sáng.Có kẻ biến thành Kam...", Price = 84489, Stock = 85, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s29478-42b838a3-5fe9-4bd6-a139-bd09cb902e6f.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Nỗi phiền muộn của công chúa Ma Cà Rồng Hikikomari", Author = @"(seed)", Publisher = @"(none)", Description = @"'… Hơ? G-Gì zợ?'", Price = 87625, Stock = 8, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s16494-0cd97b41-64c8-4949-bafa-67d3292bab5f.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Nữ Võ Sư Tóc Hồng Khốn Kiếp Của Học Viện", Author = @"(seed)", Publisher = @"(none)", Description = @"Khi những người khác chiến đấu bằng kiếm và ma thuật,Một võ sư chiến đấu bằng tay không là một sinh vật còn hạ đẳng hơn cả dã thú.Tôi từng khinh bỉ những võ sư như vậy.Vậy mà tôi lại chuyển sinh thành...", Price = 85038, Stock = 52, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s27353-fcabf397-419d-4db5-814b-efd70745c75d.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Phá Đảo Dị Giới Cùng Nữ Thần Không Tín Đồ", Author = @"(seed)", Publisher = @"(none)", Description = @"Takatsuki Makoto, một học sinh trung học bình thường và là game thủ RPG hạng nặng. Tuy nhiên, cuộc đời cậu thay đổi khi cả lớp cậu đều mất tích sau một trận bão tuyết và chuyển đến thế giới khác, vùng...", Price = 84024, Stock = 4, ImageUrl = @"https://i.hako.vip/lightnovel/covers/s14458-ee36e597-08d4-4c85-881d-553e9d2c4f70-m.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Diễn Đàn Của Thiên Ma", Author = @"(seed)", Publisher = @"(none)", Description = @"Tôi trở thành lính mới được các thiên ma cưng chiều.[Nội quy Diễn Đàn Thiên Ma]Chỉ chủ diễn đàn mới được tự xưng “bản tọa”, “bản nữ” hay bất cứ kiểu “bản…” nào khác.", Price = 82010, Stock = 28, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s29713-70f47679-bd29-4975-bf5b-82a525a0db8b.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Quyết tâm không làm cặn bã! Được tái sinh thành tên phản diện thối nát trong một con game 18+, tôi muốn sống như một nhân vật quần chúng nhờ vào những kiến thức từ cốt truyện gốc", Author = @"(seed)", Publisher = @"(none)", Description = @"Trước khi kịp nhận ra, tôi đã ở trong thế giới của một con game 18+, đầy rẫy những cuộc đấu tranh quyền lực và ma thuật.", Price = 87070, Stock = 55, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s20962-59d1442b-b77b-4809-ae8b-3995a0906f42.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Ma pháp thiếu nữ (nam) muốn nghỉ hưu", Author = @"(seed)", Publisher = @"(none)", Description = @"Tụi bây đừng có làm cái nghề này.", Price = 83710, Stock = 86, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s26326-ce28f9b6-33d4-4878-831b-4010ff1c087e.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Kimi to Boku no Saigo no Senjo, Arui wa Sekai ga Hajimaru Seisen", Author = @"(seed)", Publisher = @"(none)", Description = @"Cuộc chiến tranh trường kỳ giữa Đế Quốc - Cường Quốc Cơ Khí và Nebulis, Thiên Đường Phù Thủy đã diễn ra từ rất lâu - cho đến khi chàng chiến binh trẻ tuổi nhất, kẻ được trao cho danh hiệu của một tron...", Price = 84388, Stock = 95, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s7953-54b68c67-5467-4f87-8082-ab7dd4915049.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Ansatsusha de Aru Ore no Status ga Yuusha yori mo Akiraka ni Tsuyoi no daga", Author = @"(seed)", Publisher = @"(none)", Description = @"Theo những gì được viết trong quyển sách này...", Price = 81298, Stock = 93, ImageUrl = @"https://1.bp.blogspot.com/-ocWydPkhwig/W3sMqRT8WXI/AAAAAAABjPY/PO2N0p_Fwy8l8KelsoT2L5_yK0Zg9qB6ACHMYCw/w215/default.png", IsActive = true }, new() { CategoryId = 5, Name = @"Chuyển sinh thành bạn thuở nhỏ của tiểu thư trùm cuối sa ngã. Vì nếu tôi chết thì bad end chắc chắn xảy ra nên tôi đã trở nên mạnh nhất. Nhưng chẳng phải cô ấy đã sa ngã (hóa yandere) rồi sao?", Author = @"(seed)", Publisher = @"(none)", Description = @"Tôi, Arcs Fort, là một người chuyển sinh.Vì vậy, tôi biết rằng thế giới này chính là thế giới của tựa otome game nổi tiếng ở kiếp trước mang tên “Celestia Kingdom”.Ban đầu tôi nghĩ mình chỉ là một nhâ...", Price = 85307, Stock = 48, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s25604-26d18e3a-0970-4158-b9b0-f02409e89b9f.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"My House is a Magic Power Spot~ Just by Living there I Become the Strongest in the World", Author = @"(seed)", Publisher = @"(none)", Description = @"Sống vô tư tại nhà của mình chính là con đường ngắn nhất để mạnh nhất—-", Price = 83685, Stock = 26, ImageUrl = @"https://2.bp.blogspot.com/-yAGRlyL5sN0/Wd2I1_T-9wI/AAAAAAAAvDo/YUGmKfRfaCkg5Ylbh2q8OOs6nCkmwp3XQCHMYCw/w215/default.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Những Tiên Tử Này Toàn Bộ Đều Không Bình Thường!", Author = @"(seed)", Publisher = @"(none)", Description = @"Đầu tiên, đây là một vị tiên tử.Trước hết, chúng ta hãy thiết lập cho nàng một dung mạo hoàn mỹ.Thêm vào đó một chút cố chấp.Pha trộn thêm một chút điên cuồng.Cuối cùng, bổ sung tràn ngập sự bệnh hoạn...", Price = 84690, Stock = 72, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s25005-d9e70bd2-4c13-403e-890f-6ae5646ccb0e.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Ta Phong Thần Ở Thế Giới Bí Hiểm", Author = @"(seed)", Publisher = @"(none)", Description = @"Bạch Trà từ nhỏ thân thể yếu ớt, bệnh tật triền miên, ai nấy đều nghĩ cô không sống nổi quá hai mươi tuổi!Cho đến khi một kiện hàng của bạn cùng phòng đã gửi Bạch Trà vào một trò chơi kinh dị vô hạn.L...", Price = 86196, Stock = 55, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s23438-c08b84a3-47a9-401d-a910-2cb8924e458f.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Harry Potter Và Nàng Phù Thủy Tsundere", Author = @"(seed)", Publisher = @"(none)", Description = @"[Bìa: x/@Wwvc7qr8fvifXz]Draco Malfoy nay là Draconia Malfoid, vâng, chính là cái meme đó nhưng được viết một cách hoàn toàn nghiêm túc.", Price = 81116, Stock = 78, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s29043-29742315-4964-475c-b6e8-1044fa78030d.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Bắt Đầu Với Vai Nam Phản Diện, Nữ Đế Khóc Lóc Thảm Thiết Vì Ta", Author = @"(seed)", Publisher = @"(none)", Description = @"Tô Toàn, từng là sinh viên khoa biểu diễn nghệ thuật, bất ngờ bị xuyên không đến một thế giới nơi nữ tu sĩ mạnh mẽ vô song, còn nam tu sĩ lại yếu thế.Sinh ra đã mang số mệnh của một nam phụ phản diện...", Price = 83747, Stock = 97, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s25042-2e7f1e67-9c74-42d8-b430-f66a21248a72.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Tam Tai Giáng Thế", Author = @"(seed)", Publisher = @"(none)", Description = @"Cảm xúc là thứ ma túy của con người.Càng nếm trải nhiều, ta càng nghiện chúng.Điều khó khăn nhất chính là không để chúng nuốt chửng bản thân.Nhưng đối với tôi... mọi thứ đã quá muộn.Tôi đã bị nuốt chử...", Price = 83511, Stock = 86, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s27635-99008824-f839-4dfe-8f92-1c43d11dd6e4.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Heavy Object", Author = @"(seed)", Publisher = @"(none)", Description = @"Cuối cùng, chiến tranh vẫn không thể kết thúc. Nhưng đã có một sự chuyển biến. Ngay cả trong trái tim của một kẻ đồng lõa vô giá trị trong những vụ giết người, một kẻ thờ ơ tiếp tục công việc của mình...", Price = 81726, Stock = 27, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s24652-8a561636-2483-4e68-a11a-8d7a6100a93d.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Tôi chuyển sinh thành một tên mob tà giáo trong con game eroge toàn một lũ cuồng dại liều chết", Author = @"(seed)", Publisher = @"(none)", Description = @"Hình như tôi đã chuyển sinh thành một tên mob phe tà giáo trong một game eroge fantasy có phe chính thống và tà giáo đang đối đầu nhau.", Price = 87611, Stock = 3, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s23811-c7dfddac-4d6b-47a8-a345-efda70741123.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Võ Lâm Healer", Author = @"(seed)", Publisher = @"(none)", Description = @"'Một Trị Liệu Sư đã xuất hiện chốn Võ Lâm!'", Price = 81619, Stock = 62, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s25534-8212a23a-163f-42c9-8015-39984c31e84f.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Boushoku no Berserk ~ Ore dake Level to Iu Gainen wo Toppa Suru ~", Author = @"(seed)", Publisher = @"(none)", Description = @"Fate, một người lính gác cổng thành, sống một cuộc sống với vô vàn rắc rối.", Price = 87615, Stock = 68, ImageUrl = @"https://i.hako.vip/lightnovel/covers/s7921-8a2ff211-19a7-4f49-adda-ce9753791731-m.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Magical★Explorer", Author = @"(seed)", Publisher = @"(none)", Description = @"Có một tựa game Bishoujo huyền thoại đã làm mưa làm gió giữa các quý ông Nhật Bản.", Price = 87327, Stock = 52, ImageUrl = @"https://i.hako.vip/lightnovel/covers/s5632-f4859b6a-1754-418b-b5c4-0c3cc6a1470f-m.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Sokushi Cheat ga Saikyou Sugite, Isekai no Yatsura ga Marude Aite ni Naranai n desu ga", Author = @"(seed)", Publisher = @"(none)", Description = @"Cheat? Ma thuật vô hạn? Khả năng sử dụng tất cả các nguyên tố? Sức mạnh đó liệu có thể kết liễu tất cả trong một đòn?", Price = 79615, Stock = 2, ImageUrl = @"https://i.hako.vip/lightnovel/covers/s3390-5e9ac9b2-4665-42ed-97f6-df8274ae6485-m.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"High School DxD", Author = @"(seed)", Publisher = @"(none)", Description = @"Tôi, Hyoudou Issei, là học sinh trung học năm thứ 2 và thời gian độc thân cũng bằng số tuổi. Và, một người như tôi đã có bạn gái! Tôi xin lỗi các bạn, tôi sẽ bước đi trên con đường trưởng thành trước...", Price = 85702, Stock = 37, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s17135-b52923da-82f6-434f-a18b-27374700b6e6.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Viện trưởng phản diện đang chăm trẻ!", Author = @"(seed)", Publisher = @"(none)", Description = @"Tôi, một giáo viên mẫu giáo, đã nhập vào thân xác của tên viện trưởng tàn bạo chuyên ngược đãi nhân vật chính vốn là vật thí nghiệm.Tôi đã hết lòng nuôi dưỡng bọn trẻ, giúp chúng trốn thoát, rồi lui v...", Price = 79937, Stock = 4, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s28014-993b6753-3788-404e-a7f6-5d251b674ae2.webp", IsActive = true }, new() { CategoryId = 5, Name = @"In no jitsury okusha ni naritakute!", Author = @"(seed)", Publisher = @"(none)", Description = @"Như bao đứa trẻ yêu mến những vì anh hùng lúc còn thơ bé, một cậu bé cũng yêu mến thần tượng của mình, nhưng là những thế lực giật dây từ trong bóng tối. Sau khi che giấu sức mạnh của bản thân và sống...", Price = 88992, Stock = 71, ImageUrl = @"https://4.bp.blogspot.com/-lq-SIymkWdA/W0BzNidSGCI/AAAAAAABYxw/bMQVMQMUxzcyDbWbRqXm8wVIRl_xy7FmQCHMYCw/w215/default.png", IsActive = true }, new() { CategoryId = 5, Name = @"HƯỚNG DẪN TẬN DIỆT SIÊU NHÂN", Author = @"(seed)", Publisher = @"(none)", Description = @"Ngày 1 tháng 7 năm 2026, Kha Minh Khánh xuyên không.Thứ duy nhất mà cậu nhận là một bản án tử hình được ngụy trang dưới cái tên 'nhiệm vụ'.『Hệ thống Tận Diệt đã kích hoạt.』『Nhiệm vụ chính tuyến: Tậ...", Price = 84663, Stock = 57, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s27812-678c0cbb-a6a0-4b74-8731-9cf7ad463cdc.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Toaru Majutsu no Index", Author = @"(seed)", Publisher = @"(none)", Description = @"Toaru Majutsu no Index diễn ra ở Thành Phố Học Viện, một thành phố công nghệ kĩ thuật cao nằm ở phía tây Tokyo, là nơi phát triển sức mạnh của các học sinh được biết như là các siêu năng lực gia. Tuy...", Price = 83532, Stock = 13, ImageUrl = @"https://3.bp.blogspot.com/-258GfyYPMPA/WO2vdY6V52I/AAAAAAAAJzE/5F9n5EIsq84/w215/series_31.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Mắc kẹt trong phần mở đầu suốt 30 năm", Author = @"(seed)", Publisher = @"(none)", Description = @"Tôi đã xuyên không vào một trò chơi mà mình chưa từng biết đến.Tôi cứ tưởng đó là một thế giới nhập vai (RPG) xuất sắc và đã dành trọn 30 năm cuộc đời cho nó.Tôi giải ngũ với tư cách là một anh hùng c...", Price = 84418, Stock = 82, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s25823-19491527-3aba-42f7-bac2-bf009454fec3.webp", IsActive = true }, new() { CategoryId = 5, Name = @"Long Tộc", Author = @"(seed)", Publisher = @"(none)", Description = @"'Dragon Raja' là một loạt tiểu thuyết dài kỳ thuộc thể loại kỳ ảo do tác giả Giang Nam sáng tác.", Price = 82253, Stock = 68, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s22031-f203b086-5eff-4fa9-9cef-c4eaedb668b7.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Raising Villains the Right Way", Author = @"(seed)", Publisher = @"(none)", Description = @"Suốt mười năm, tôi đứng sau hậu thuẫn cho các phản diện với mục đích nhằm cải tạo họ. Nhưng đến cuối cùng, tôi lại trở thành kẻ chủ mưu tối thượng, thao túng toàn bộ bóng tối của vương quốc", Price = 88373, Stock = 6, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s24300-850eaec6-6c19-49c1-924b-ef5c9657089d.jpg", IsActive = true }, new() { CategoryId = 5, Name = @"Đăng Nhập Võ Lâm", Author = @"(seed)", Publisher = @"(none)", Description = @"Một kỷ nguyên mà các thợ săn phát triển mạnh trong việc săn quái vật đến từ Gates. Jin Tae-Kyung là một thợ săn hạng thấp, người nhặt được một cỗ máy VR, và vô tình đăng nhập vào trò chơi, lấy bối cản...", Price = 79489, Stock = 70, ImageUrl = @"https://i2.hako.vip/ln/series/covers/s29514-1b238ec6-3d85-459f-9c0d-a95b6a457a9d.webp", IsActive = true } };
            
            context.Products.AddRange(products);
            await context.SaveChangesAsync();
            Console.WriteLine($"====================Database seeded successfully with {products.Count} products.");
        }

        // ===================================== 
        // ===================================== 


        /// <summary>
        /// Add Random User + Order
        /// </summary>
        /// <param name="context"></param>
        /// <param name="userManager"></param>
        /// <param name="roleManager"></param>
        /// <param name="userCount"></param>
        /// <param name="ordersPerUser"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public static async Task SeedRandomUsersAndOrders(
            ApplicationDbContext context,
            UserManager<User> userManager,
            RoleManager<IdentityRole> roleManager,
            int userCount,
            int ordersPerUser) {

            ArgumentOutOfRangeException.ThrowIfNegative(userCount);
            ArgumentOutOfRangeException.ThrowIfNegative(ordersPerUser);

            if (userCount == 0) {
                return;
            }

            const string userRole = "User";
            if (!await roleManager.RoleExistsAsync(userRole)) {
                var roleResult = await roleManager.CreateAsync(new IdentityRole(userRole));
                EnsureIdentitySucceeded(roleResult, $"create the {userRole} role");
            }

            var products = ordersPerUser == 0
                ? new List<Product>()
                : await context.Products
                    .Where(product => product.IsActive)
                    .ToListAsync();

            if (ordersPerUser > 0 && products.Count == 0) {
                throw new InvalidOperationException("Cannot seed orders because there are no active products.");
            }

            string[] names ={"Nguyễn Minh Anh", "Trần Hoàng Nam", "Lê Thị Thu Hà", "Phạm Quốc Bảo", "Vũ Ngọc Lan", "Đặng Gia Huy", "Bùi Khánh Linh", "Hoàng Đức Thành"};
            string[] addresses = { "Quận 1, TP.HCM", "Quận 3, TP.HCM", "Bình Thạnh, TP.HCM", "Cầu Giấy, Hà Nội", "Hải Châu, Đà Nẵng", "Ninh Kiều, Cần Thơ"};
            string[] notes =
            {
                "Gọi điện trước khi giao hàng.",
                "Giao giờ hành chính giúp mình nhé.",
                "Bọc sách cẩn thận giúp mình."
            };
            var statuses = Enum.GetValues<OrderStatus>();

            for (var userIndex = 0; userIndex < userCount; userIndex++) {
                var uniqueId = Guid.NewGuid().ToString("N");
                var user = new User {
                    UserName = $"seed-{uniqueId}@fake.com",
                    Email = $"seed-{uniqueId}@fake.com",
                    FullName = names[Random.Shared.Next(names.Length)],
                    Phone = $"09{Random.Shared.Next(100000000, 1000000000)}",
                    Address = addresses[Random.Shared.Next(addresses.Length)],
                    EmailConfirmed = true, IsActive = true, IsDeleted = false, CreatedAt = DateTime.UtcNow
                };

                var createResult = await userManager.CreateAsync(user, "Password1!");
                EnsureIdentitySucceeded(createResult, $"create generated user {user.Email}");

                var roleAssignmentResult = await userManager.AddToRoleAsync(user, userRole);
                EnsureIdentitySucceeded(roleAssignmentResult, $"assign the {userRole} role to {user.Email}");

                for (var orderIndex = 0; orderIndex < ordersPerUser; orderIndex++) {
                    var orderTime = DateTime.UtcNow.AddDays(-Random.Shared.Next(0, 366));
                    var selectedProducts = products
                        .OrderBy(_ => Random.Shared.Next())
                        .Take(Random.Shared.Next(1, Math.Min(3, products.Count) + 1))
                        .ToList();
                    var order = new Order {
                        UserId = user.Id,
                        CustomerName = user.FullName,
                        Phone = user.Phone!, Address = user.Address!,
                        Note = notes[Random.Shared.Next(notes.Length)],
                        Status = (byte)statuses[Random.Shared.Next(statuses.Length)], CreatedAt = orderTime
                    };

                    foreach (var product in selectedProducts) {
                        var quantity = Random.Shared.Next(1, 4);
                        order.TotalAmount += product.Price * quantity;
                        order.OrderItems ??= new List<OrderItem>();
                        order.OrderItems.Add(new OrderItem {
                            ProductId = product.Id,
                            Quantity = quantity,
                            Price = product.Price,
                            CreatedAt = orderTime
                        });
                    }

                    context.Orders.Add(order);
                }
            }

            await context.SaveChangesAsync();
        }
        private static void EnsureIdentitySucceeded(IdentityResult result, string operation)
        {
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(error => error.Description));
                throw new InvalidOperationException($"Failed to {operation}: {errors}");
            }
        }

    }
}