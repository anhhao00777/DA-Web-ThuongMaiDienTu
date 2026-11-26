using EcoWebApp.Data;
using EcoWebApp.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace EcoWebApp.Tests;

public class CategoryServiceTests
{
    private ApplicationDbContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new ApplicationDbContext(options);
    }

    private CategoryManagerController CreateController(ApplicationDbContext context)
    {
        var httpContext = new DefaultHttpContext();
        var tempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>());
        return new CategoryManagerController(context)
        {
            ControllerContext = new ControllerContext { HttpContext = httpContext },
            TempData = tempData
        };
    }

    [Fact]
    public async Task DeleteConfirmed_CategoryWithProducts_ShouldRejectAndKeepActive()
    {
        // Arrange
        using var context = GetInMemoryDbContext();
        var category = new Category { Id = 1, Name = "Lập trình", IsDeleted = false };
        var product = new Product 
        { 
            Id = 1, 
            Name = "Clean Code", 
            Description = "Sách lập trình",
            Author = "Robert C. Martin",
            Publisher = "NXB Thế Giới",
            ImageUrl = "/img/default.jpg",
            CategoryId = 1, 
            Price = 150000, 
            Stock = 10, 
            IsDeleted = false 
        };
        context.Categories.Add(category);
        context.Products.Add(product);
        await context.SaveChangesAsync();

        var controller = CreateController(context);

        // Act
        var result = await controller.DeleteConfirmed(1);

        // Assert
        var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirectResult.ActionName);

        var updatedCategory = await context.Categories.IgnoreQueryFilters().FirstOrDefaultAsync(c => c.Id == 1);
        Assert.NotNull(updatedCategory);
        Assert.False(updatedCategory.IsDeleted); 
        Assert.NotNull(controller.TempData["ErrorMessage"]);
    }

    [Fact]
    public async Task DeleteConfirmed_DeletedCategory_ShouldRestoreSuccessfully()
    {
        // Arrange
        using var context = GetInMemoryDbContext();
        var category = new Category { Id = 2, Name = "Văn học", IsDeleted = true };
        context.Categories.Add(category);
        await context.SaveChangesAsync();

        var controller = CreateController(context);

        // Act
        var result = await controller.DeleteConfirmed(2);

        // Assert
        var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirectResult.ActionName);

        var restoredCategory = await context.Categories.IgnoreQueryFilters().FirstOrDefaultAsync(c => c.Id == 2);
        Assert.NotNull(restoredCategory);
        Assert.False(restoredCategory.IsDeleted);
        Assert.NotNull(controller.TempData["SuccessMessage"]);
    }
}