using System;
using System.Threading.Tasks;
using EcoWebApp.Data;
using EcoWebApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EcoWebApp.Tests
{
    public class CategoryServiceTests
    {
        private ApplicationDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task DeleteConfirmed_CategoryWithProducts_ShouldSoftDeleteAndKeepProducts()
        {
            // Arrange: Dữ liệu mẫu từ DataSeeder (Danh mục Văn Học & Tiểu Thuyết + Sách Nhà Giả Kim)
            using var context = GetInMemoryDbContext();
            var category = new Category
            {
                Name = "Văn Học & Tiểu Thuyết",
                Description = "Tiểu thuyết kinh điển, văn học hiện đại trong và ngoài nước",
                CreatedAt = DateTime.Now.AddDays(-25),
                IsDeleted = false
            };
            context.Categories.Add(category);
            await context.SaveChangesAsync();

            var product = new Product
            {
                CategoryId = category.Id,
                Name = "Nhà Giả Kim (The Alchemist)",
                Author = "Paulo Coelho",
                Publisher = "NXB Hội Nhà Văn",
                Description = "Hành trình phiêu lưu đi tìm kho báu và lẽ sống của chàng chăn cừu Santiago qua sa mạc Sahara.",
                Price = 79000m,
                Stock = 120,
                ImageUrl = "https://covers.openlibrary.org/b/isbn/9780061122415-L.jpg",
                IsActive = true,
                IsDeleted = false
            };
            context.Products.Add(product);
            await context.SaveChangesAsync();

            var controller = new CategoryManagerController(context);

            // Act: Xóa mềm danh mục đang có sản phẩm
            var result = await controller.DeleteConfirmed(category.Id);

            // Assert: Danh mục chuyển sang trạng thái Deleted (IsDeleted = true), sản phẩm bên trong vẫn giữ nguyên
            var dbCategory = await context.Categories.IgnoreQueryFilters().FirstOrDefaultAsync(c => c.Id == category.Id);
            Assert.NotNull(dbCategory);
            Assert.True(dbCategory!.IsDeleted);

            var dbProduct = await context.Products.IgnoreQueryFilters().FirstOrDefaultAsync(p => p.Id == product.Id);
            Assert.NotNull(dbProduct);
            Assert.False(dbProduct!.IsDeleted);

            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirectResult.ActionName);
        }

        [Fact]
        public async Task DeleteConfirmed_DeletedCategory_ShouldRestoreSuccessfully()
        {
            // Arrange: Danh mục đang bị xóa mềm (IsDeleted = true)
            using var context = GetInMemoryDbContext();
            var category = new Category
            {
                Name = "Sách Thiếu Nhi",
                Description = "Truyện cổ tích, khoa học khám phá dành cho thiếu nhi",
                CreatedAt = DateTime.Now.AddDays(-25),
                IsDeleted = true
            };
            context.Categories.Add(category);
            await context.SaveChangesAsync();

            var controller = new CategoryManagerController(context);

            // Act: Bấm Restore (gọi lại DeleteConfirmed để khôi phục)
            var result = await controller.DeleteConfirmed(category.Id);

            // Assert: Danh mục được khôi phục về Active (IsDeleted = false)
            var dbCategory = await context.Categories.IgnoreQueryFilters().FirstOrDefaultAsync(c => c.Id == category.Id);
            Assert.NotNull(dbCategory);
            Assert.False(dbCategory!.IsDeleted);

            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirectResult.ActionName);
        }
    }
}