using System.Collections.Generic;
using System.Threading.Tasks;
using EcoWebApp.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;
using Xunit;

namespace EcoWebApp.Tests
{
    public class UserServiceTests
    {
        private Mock<UserManager<User>> GetMockUserManager()
        {
            var store = new Mock<IUserStore<User>>();
            return new Mock<UserManager<User>>(
                store.Object, null!, null!, null!, null!, null!, null!, null!, null!);
        }

        private UserManagerController CreateController(Mock<UserManager<User>> mockUserManager)
        {
            var controller = new UserManagerController(mockUserManager.Object);
            var httpContext = new DefaultHttpContext();
            controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
            controller.TempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>());
            return controller;
        }

        [Fact]
        public async Task LockedConfirmed_ActiveNormalUser_ShouldLockAccount()
        {
            // 1. Arrange: Tài khoản thường đang hoạt động (IsActive = true)
            var mockUserManager = GetMockUserManager();
            var user = new User
            {
                Id = "user-01",
                FullName = "Nguyen Van A",
                Email = "usera@gmail.com",
                IsActive = true
            };

            mockUserManager.Setup(m => m.FindByIdAsync("user-01")).ReturnsAsync(user);
            mockUserManager.Setup(m => m.IsInRoleAsync(user, "Admin")).ReturnsAsync(false);
            mockUserManager.Setup(m => m.UpdateAsync(user)).ReturnsAsync(IdentityResult.Success);

            var controller = CreateController(mockUserManager);
            var result = await controller.LockedConfirmed("user-01");

            Assert.False(user.IsActive);
            mockUserManager.Verify(m => m.UpdateAsync(user), Times.Once);
            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirectResult.ActionName);
        }

        [Fact]
        public async Task LockedConfirmed_LockedNormalUser_ShouldUnlockAccount()
        {
            var mockUserManager = GetMockUserManager();
            var user = new User
            {
                Id = "user-02",
                FullName = "Tran Thi B",
                Email = "userb@gmail.com",
                IsActive = false
            };

            mockUserManager.Setup(m => m.FindByIdAsync("user-02")).ReturnsAsync(user);
            mockUserManager.Setup(m => m.IsInRoleAsync(user, "Admin")).ReturnsAsync(false);
            mockUserManager.Setup(m => m.UpdateAsync(user)).ReturnsAsync(IdentityResult.Success);

            var controller = CreateController(mockUserManager);

            var result = await controller.LockedConfirmed("user-02");

            Assert.True(user.IsActive);
            mockUserManager.Verify(m => m.UpdateAsync(user), Times.Once);
            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirectResult.ActionName);
        }

        [Fact]
        public async Task LockedConfirmed_AdminUser_ShouldRejectAndKeepActive()
        {
            var mockUserManager = GetMockUserManager();
            var adminUser = new User
            {
                Id = "admin-01",
                FullName = "Quan Tri Vien",
                Email = "admin@gmail.com",
                IsActive = true
            };

            mockUserManager.Setup(m => m.FindByIdAsync("admin-01")).ReturnsAsync(adminUser);
            mockUserManager.Setup(m => m.IsInRoleAsync(adminUser, "Admin")).ReturnsAsync(true);

            var controller = CreateController(mockUserManager);
            var result = await controller.LockedConfirmed("admin-01");
            Assert.True(adminUser.IsActive);
            mockUserManager.Verify(m => m.UpdateAsync(It.IsAny<User>()), Times.Never);
            Assert.Equal("Không thể khóa tài khoản Quản trị viên (Admin).", controller.TempData["Error"]);
            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirectResult.ActionName);
        }

        [Fact]
        public async Task LockedConfirmed_UserNotFound_ShouldReturnNotFound()
        {
            var mockUserManager = GetMockUserManager();
            mockUserManager.Setup(m => m.FindByIdAsync("id-khong-ton-tai")).ReturnsAsync((User?)null);

            var controller = CreateController(mockUserManager);

            // 2. Act
            var result = await controller.LockedConfirmed("id-khong-ton-tai");

            // 3. Assert
            Assert.IsType<NotFoundResult>(result);
        }
    }
}