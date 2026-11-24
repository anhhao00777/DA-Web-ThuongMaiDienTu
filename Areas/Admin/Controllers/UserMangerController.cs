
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

    public UserManagerController(UserManager<User> userManager)
    {
        _userManager = userManager;
    }

    // GET: Users
    public async Task<IActionResult> Index(string? keyword, int page = 1)
    {
        int pageSize = 20;
        if (page < 1) page = 1;

        //xây dựng câu truy vấn động trước khi thực thi.
        //_userManager.Users đã là IQueryable<User> nên bỏ IQueryable().
        var users = _userManager.Users;

        var cleanKey = keyword?.Trim();
        if (!string.IsNullOrWhiteSpace(cleanKey))
        {
            users = users.Where(x => x.Email != null && x.Email.Trim().Contains(cleanKey));
        }

        var totalUsers = await users.CountAsync();
        var userList = await users.OrderBy(x => x.Email).Skip((page - 1) * pageSize)
           .Take(pageSize).ToListAsync();

        ViewBag.Page = page;
        ViewBag.TotalUsers = totalUsers;
        ViewBag.TotalPages = (int) Math.Ceiling( (double) totalUsers / pageSize);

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
            UserName = user.UserName ,
            FullName = user.FullName,
            Email = user.Email,
            Phone = user.Phone,
            Address = user.Address,
            CreatedAt = user.CreatedAt,
            IsActive = user.IsActive,
            Role = role ?? "User"
        };
    }

    // GET: /Admin/UserManager/Details/{id}
    public async Task<IActionResult> Details(string id)
    {
        var model = await GetUserViewModel(id);

        if (model == null)
            return NotFound();

        return View(model);
    }

    // GET: /Admin/UserManager/Locked/{id}
    public async Task<IActionResult> Locked(string? id)
    {
        if (string.IsNullOrEmpty(id))
            return NotFound();

        var model = await GetUserViewModel(id);

        if (model == null)
            return NotFound();

        if (model.Role == "Admin")
        {
            TempData["Error"] = "Không thể khóa tài khoản Quản trị viên (Admin).";
            return RedirectToAction(nameof(Index));
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LockedConfirmed(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
            return NotFound();

        if (await _userManager.IsInRoleAsync(user, "Admin") == true)
        {
            TempData["Error"] = "Không thể khóa tài khoản Quản trị viên (Admin).";
            return RedirectToAction(nameof(Index));
        }

        user.IsActive = !user.IsActive;

        var updateResult = await _userManager.UpdateAsync(user);

        if (!updateResult.Succeeded)
        {
            TempData["Error"] = "Có lỗi xảy ra khi cập nhật trạng thái tài khoản.";
        }
    
        return RedirectToAction(nameof(Index));
    
    }
}

