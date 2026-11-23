using EcoWebApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace EcoWebApp.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        //service chuyên quản lý đăng nhập và đăng xuất, dung cho đổi mật khẩu
        //private readonly RoleManager<IdentityRole> _roleManager;

        public AccountController(UserManager<User> userManager, SignInManager<User> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            //_roleManager = roleManager;
        }
        

        public async Task<IActionResult> Index()
        {
            //Identity tự biết người dùng đang đăng nhập là ai thông qua Cookie/Claims.
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                //Yêu cầu đăng nhập lại(tự động chuyển hướng đến trang Login)
                return Challenge();
            }

            var profile = new ProfileViewModel
            {
                FullName = user.FullName,
                UserName = user.UserName ?? "",
                Email = user.Email ?? "",
                Phone = user.Phone ?? "Chưa cập nhật",
                Address = user.Address ?? "Chưa cập nhật",
                CreatedAt = user.CreatedAt
            };
            return View(profile);
        }

        public async Task<IActionResult> Edit()
        {
            //Identity tự biết người dùng đang đăng nhập là ai thông qua Cookie/Claims.
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                //Yêu cầu đăng nhập lại(tự động chuyển hướng đến trang Login)
                return Challenge();
            }

            var profile = new ProfileViewModel
            {
                FullName = user.FullName,
                UserName = user.UserName ?? "",
                Email = user.Email ?? "",
                Phone = user.Phone ?? "Chưa cập nhật",
                Address = user.Address ?? "Chưa cập nhật",
                CreatedAt = user.CreatedAt
            };

            return View(profile);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProfileViewModel profile)
        {
            if (!ModelState.IsValid)
            {
                return View(profile);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Index");
            }

            user.FullName = profile.FullName;
            user.UserName = profile.UserName;
            user.Phone = profile.Phone;
            user.Address = profile.Address;

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
                ViewBag.Message = "Cập nhật thông tin thành công!";
            else
                ViewBag.Message = "Lỗi";

            return RedirectToAction("Index");
        }

        public  IActionResult ChangePassword()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);

            //phòng trường hợp người dùng chưa đăng nhập, phiên hết hạn,
            //hoặc tài khoản đã bị xóa khỏi Database nhưng trình duyệt vẫn còn lưu Cookie cũ
            if (user == null)
            {
                return Challenge();//chuyển người dùng chưa đăng nhập đến trang Login.
            }

            var result = await _userManager.ChangePasswordAsync( user, 
                model.CurrentPassword, model.NewPassword);

            if (result.Succeeded)
            {
                ViewBag.SuccessMessage = "Password changed successfully.";
            }
            else
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }

            return RedirectToAction("Index");
        }
    }
}
