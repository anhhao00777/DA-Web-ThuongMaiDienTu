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
    public class CartControllerTests
    {
        private ApplicationDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task AddToCart_QuantityExceedsStock_ShouldBeRejected()
        {
            // 1. Arrange: Tạo sách Clean Code với tồn kho = 5, đang hoạt động (IsActive = true, IsDeleted = false)[cite: 6]
            using var context = GetInMemoryDbContext();
            var product = new Product
            {
                Id = 1,
                Name = "Clean Code",
                Price = 160000,
                Stock = 5,
                IsActive = true,
                IsDeleted = false,
                Author="",
                Publisher="",
                ImageUrl = ""
            };
            context.Products.Add(product);
            await context.SaveChangesAsync();

            var controller = new CartController(context);

            // Giả lập người dùng đã đăng nhập với NameIdentifier = "user-test-01"[cite: 6]
            var user = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, "user-test-01")
            }, "mock"));

            var httpContext = new DefaultHttpContext { User = user };
            controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
            controller.TempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>());

            // 2. Act: Khách cố tình thêm 6 cuốn vào giỏ (vượt quá tồn kho 5)[cite: 6]
            var result = await controller.AddToCart(id: 1, quantity: 6);

            // 3. Assert: Kiểm tra hệ thống từ chối thêm vào giỏ, báo lỗi TempData["Error"] và chuyển hướng về trang sản phẩm[cite: 6]
            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirectResult.ActionName);
            Assert.Equal("Product", redirectResult.ControllerName);
            Assert.Equal("Không đủ số lượng trong kho (Tối đa: 5).", controller.TempData["Error"]);
            Assert.Empty(await context.CartItems.ToListAsync()); // Giỏ hàng phải trống, không lưu bản ghi vượt tồn kho
        }
    }
}