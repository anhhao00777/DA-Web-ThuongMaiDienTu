using EcoWebApp.Data;
using EcoWebApp.Models;
using EcoWebApp.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace EcoWebApp.Tests
{
    public class CategoryServiceTests
    {
        private ApplicationDbContext CreateInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task DeleteCategoryAsync_WhenCategoryHasProducts_ShouldThrowAndNotDelete()
        {
            // Arrange
            using var context = CreateInMemoryContext();
            var category = new Category
            {
                Id = 1,
                Name = "Văn Học & Tiểu Thuyết",
                IsDeleted = false
            };
            var product = new Product
            {
                Id = 1,
                CategoryId = 1,
                Name = "Nhà Giả Kim",
                Author = "Paulo Coelho",
                Publisher = "NXB Hội Nhà Văn",
                ImageUrl = "https://covers.openlibrary.org/b/isbn/9780061122415-L.jpg",
                Price = 79000m,
                Stock = 50,
                IsActive = true,
                IsDeleted = false
            };

            context.Categories.Add(category);
            context.Products.Add(product);
            await context.SaveChangesAsync();

            var service = new CategoryService(context);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.DeleteCategoryAsync(1));

            Assert.Equal("Không thể xóa danh mục đang có sản phẩm.", exception.Message);

            var categoryInDb = await context.Categories
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(c => c.Id == 1);
            Assert.NotNull(categoryInDb);
            Assert.False(categoryInDb!.IsDeleted);
        }

        [Fact]
        public async Task DeleteCategoryAsync_WhenCategoryHasNoProducts_ShouldSoftDeleteSuccessfully()
        {
            // Arrange
            using var context = CreateInMemoryContext();
            var category = new Category
            {
                Id = 2,
                Name = "Danh Mục Trống",
                IsDeleted = false
            };

            context.Categories.Add(category);
            await context.SaveChangesAsync();

            var service = new CategoryService(context);

            // Act
            var result = await service.DeleteCategoryAsync(2);

            // Assert
            Assert.True(result);

            var categoryInDb = await context.Categories
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(c => c.Id == 2);
            Assert.NotNull(categoryInDb);
            Assert.True(categoryInDb!.IsDeleted);
        }
    }
}