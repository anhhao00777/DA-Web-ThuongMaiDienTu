
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using EcoWebApp.Models;
using EcoWebApp.Areas.Admin.Models;
using EcoWebApp.Data;
using Microsoft.AspNetCore.Authorization;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class UserManagerController : Controller
{
    private readonly UserManager<User> _userManager;
    //private readonly RoleManager<IdentityRole> _roleManager;

    public UserManagerController(UserManager<User> userManager)
    {
        _userManager = userManager;
        //_roleManager = roleManager;
    }
    // GET: Users
    public async Task<IActionResult> Index(string? keyword, int page = 1)
    {
        int pageSize = 20;
        //xây dựng câu truy vấn động trước khi thực thi.
        var users = _userManager.Users;
        //_userManager.Users đã là IQueryable<User> nên bỏ IQueryable().

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            users = users.Where(x => x.Email.Contains(keyword));
            if (users == null)
                return View();
        }
        var totalUsers = await users.CountAsync();
        var userList = await users
           .OrderBy(x => x.FullName)
           .Skip((page - 1) * pageSize)
           .Take(pageSize)
           .ToListAsync();

        ViewBag.Page = page;
        ViewBag.TotalUsers = totalUsers;
        ViewBag.TotalPages =
            (int)Math.Ceiling(
                (double)totalUsers / pageSize);

        ViewBag.Keyword = keyword;

        var listUsers = new List<UserViewModel>();

        foreach (var user in userList)
        {
            var roles = await _userManager.GetRolesAsync(user);

            listUsers.Add(new UserViewModel
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = string.Join(", ", roles),
                CreatedAt = user.CreatedAt,
                IsActive = user.IsActive,
                IsDeleted = user.IsDeleted,
            });
        }

        return View(listUsers);
    }

    private async Task<UserViewModel> GetUserViewModel(string id)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user == null)
            return null;

        var role = (await _userManager.GetRolesAsync(user))
            .FirstOrDefault();

        return new UserViewModel
        {
            Id = user.Id,
            UserName = user.UserName,
            FullName = user.FullName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            Address = user.Address,
            CreatedAt = user.CreatedAt,
            IsDeleted = user.IsDeleted,
            IsActive = user.IsActive,
            Role = role
        };
    }

    // GET: /Admin/UserManager/Details/{id}
    public async Task<IActionResult> Details(string? id)
    {
        var model = await GetUserViewModel(id);

        if (model == null)
            return NotFound();

        return View(model);
    }

    // GET: /Admin/UserManager/Edit/{id}
    public async Task<IActionResult> Edit(string? id)
    {
        var model = await GetUserViewModel(id);

        if (model == null)
            return NotFound();

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, UserViewModel model)
    {
        if (id != model.Id)
            return NotFound(); // ko tim thay

        if (!ModelState.IsValid)
            return View(model); // Lỗi sai kieu dữ liệu ko chuyển trang.

        var user = await _userManager.FindByIdAsync(id);

        if (user == null)
            return NotFound();

        user.IsActive = model.IsActive;

        // Cập nhật trạng thái
        user.IsActive = model.IsActive;

        var updateResult = await _userManager.UpdateAsync(user);

        if (!updateResult.Succeeded)
        {
            foreach (var error in updateResult.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View(model);
        }

        // Cap nhat role
        // Lay role trong CSDL
        var currentRole = (await _userManager.GetRolesAsync(user)).FirstOrDefault();

        // Khac role moi thuc hien
        if (currentRole != model.Role)
        {
            //kiểm tra currentRole có null hoặc rỗng ("") hay không, dk dung khac rong.
            if (!string.IsNullOrEmpty(currentRole))
            {
                var removeResult =
                    await _userManager.RemoveFromRoleAsync(user, currentRole);

                if (!removeResult.Succeeded) // Kiem tra có thành công không
                {
                    foreach (var error in removeResult.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }

                    return View(model); //Xóa role không thanh công, ko chuyen trang.
                }
            }

            var addResult = await _userManager.AddToRoleAsync(user, model.Role);

            if (!addResult.Succeeded)
            {
                foreach (var error in addResult.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }

                return View(model);
            }
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(string? id)
    {
        var model = await GetUserViewModel(id);

        if (model == null)
            return NotFound();

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id, UserViewModel model)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user == null)
            return NotFound();

        user.IsDeleted = !user.IsDeleted;

        await _userManager.UpdateAsync(user);

        return RedirectToAction(nameof(Index));
    }
}

