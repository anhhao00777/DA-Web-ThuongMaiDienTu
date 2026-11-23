using System;
using System.Security.Claims;
using System.Threading.Tasks;
using EcoWebApp.Controllers;
using EcoWebApp.Data;
using EcoWebApp.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace EcoWebApp.Tests
{
    public class SearchHomeControllerTests {
        private ApplicationDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task SearchRange()
        {
            // 1. Arrange: Tạo sách Clean Code với tồn kho = 5, đang hoạt động (IsActive = true, IsDeleted = false)[cite: 6]
            using var context = GetInMemoryDbContext();
            await AddData(context);

            var controller = new HomeController(context);

            var httpContext = new DefaultHttpContext();
            controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
            controller.TempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>());

            ProductSearchInput searchInput = new() {
                Keyword = "",
                SortBy = "newest",
                Category = "Kinh Tế & Khởi Nghiệp",
                MinPrice = 150000,
                MaxPrice = 200000,
                PageIndex = 1,
                PageSize = 10
            };

            var result = await controller.Search(searchInput);
            var viewResult = Assert.IsType<ViewResult>(result);
            ProductSearchViewModel model = (ProductSearchViewModel)viewResult.Model;
            Assert.Null(viewResult.ViewName);
            Assert.Contains("Tư Duy Nhanh Và Chậm", model.Results.First().Name);
            Assert.Equal("189000", model.Results.First().Price.ToString());
        }


        public static async Task AddData(ApplicationDbContext context) {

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
        }
    }
}