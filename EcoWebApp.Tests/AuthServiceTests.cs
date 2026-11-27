using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EcoWebApp.Areas.Identity.Pages.Account;
using EcoWebApp.Data;
using EcoWebApp.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace EcoWebApp.Tests
{
    public class AuthServiceTests
    {
        private ApplicationDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        private Mock<UserManager<User>> GetMockUserManager(IUserStore<User> store)
        {
            var mock = new Mock<UserManager<User>>(
                store, null!, null!, null!, null!, null!, null!, null!, null!);
            mock.Setup(m => m.SupportsUserEmail).Returns(true);
            return mock;
        }

        private Mock<SignInManager<User>> GetMockSignInManager(UserManager<User> userManager)
        {
            var contextAccessor = new Mock<IHttpContextAccessor>();
            var claimsFactory = new Mock<IUserClaimsPrincipalFactory<User>>();
            return new Mock<SignInManager<User>>(
                userManager,
                contextAccessor.Object,
                claimsFactory.Object,
                null!, null!, null!, null!);
        }
        [Fact]
        public async Task Register_DuplicateEmail_ShouldBeRejected()
        {
            var emailStoreMock = new Mock<IUserEmailStore<User>>();
            var mockUserManager = GetMockUserManager(emailStoreMock.Object);
            var mockSignInManager = GetMockSignInManager(mockUserManager.Object);
            var mockLogger = new Mock<ILogger<RegisterModel>>();
            var mockEmailSender = new Mock<IEmailSender>();

            mockSignInManager
                .Setup(s => s.GetExternalAuthenticationSchemesAsync())
                .ReturnsAsync(new List<AuthenticationScheme>());

            mockUserManager
                .Setup(u => u.CreateAsync(It.IsAny<User>(), It.IsAny<string>()))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError
                {
                    Code = "DuplicateEmail",
                    Description = "Email is already taken."
                }));

            var registerModel = new RegisterModel(
                mockUserManager.Object,
                emailStoreMock.Object,
                mockSignInManager.Object,
                mockLogger.Object,
                mockEmailSender.Object)
            {
                PageContext = new PageContext { HttpContext = new DefaultHttpContext() },
                Url = Mock.Of<IUrlHelper>(u => u.Content(It.IsAny<string>()) == "/"),
                Input = new RegisterModel.InputModel
                {
                    Email = "trungemail@gmail.com",
                    FullName = "Nguyen Van A",
                    Password = "Password@123",
                    ConfirmPassword = "Password@123"
                }
            };
            var result = await registerModel.OnPostAsync();
            Assert.IsType<PageResult>(result);
            Assert.False(registerModel.ModelState.IsValid);
            var errors = registerModel.ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage);
            Assert.Contains("Email này đã được đăng ký.", errors);
            mockSignInManager.Verify(s => s.SignInAsync(It.IsAny<User>(), It.IsAny<bool>(), It.IsAny<string>()), Times.Never);
        }

        // Case 2: Đăng nhập tài khoản bị khóa bị từ chối
        [Fact]
        public async Task Login_LockedAccount_ShouldBeRejected()
        {
            using var context = GetInMemoryDbContext();
            var lockedUser = new User
            {
                Id = "locked-user-01",
                UserName = "bikhoa@gmail.com",
                Email = "bikhoa@gmail.com",
                FullName = "Tai Khoan Bi Khoa",
                IsActive = false,
                IsDeleted = false
            };
            context.Users.Add(lockedUser);
            await context.SaveChangesAsync();

            var userStoreMock = new Mock<IUserStore<User>>();
            var mockUserManager = GetMockUserManager(userStoreMock.Object);
            var mockSignInManager = GetMockSignInManager(mockUserManager.Object);
            var mockLogger = new Mock<ILogger<LoginModel>>();

            mockSignInManager
                .Setup(s => s.GetExternalAuthenticationSchemesAsync())
                .ReturnsAsync(new List<AuthenticationScheme>());

            var loginModel = new LoginModel(
                mockSignInManager.Object,
                mockLogger.Object,
                context)
            {
                PageContext = new PageContext { HttpContext = new DefaultHttpContext() },
                Url = Mock.Of<IUrlHelper>(u => u.Content(It.IsAny<string>()) == "/"),
                Input = new LoginModel.InputModel
                {
                    Email = "bikhoa@gmail.com",
                    Password = "Password@123",
                    RememberMe = false
                }
            };

            var result = await loginModel.OnPostAsync();
            Assert.IsType<PageResult>(result);
            Assert.False(loginModel.ModelState.IsValid);
            var errors = loginModel.ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage);
            Assert.Contains("Tài khoản của bạn đã bị khóa. Vui lòng liên hệ quản trị viên.", errors);
            mockSignInManager.Verify(
                s => s.PasswordSignInAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<bool>()),
                Times.Never);
        }
    }
}