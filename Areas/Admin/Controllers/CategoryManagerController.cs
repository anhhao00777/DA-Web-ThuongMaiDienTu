using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcoWebApp.Models;
using EcoWebApp.Data;
using Microsoft.AspNetCore.Authorization;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class CategoryManagerController : Controller
{
    private readonly ApplicationDbContext _context;

    public CategoryManagerController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: CATEGORYS
    public async Task<IActionResult> Index()
    {
        return View(await _context.Categories.IgnoreQueryFilters().ToListAsync());
    }

    // GET: CATEGORYS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var category = await _context.Categories
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(m => m.Id == id);
        if (category == null)
        {
            return NotFound();
        }

        return View(category);
    }

    // GET: CATEGORYS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: CATEGORYS/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Name,Description")] Category category)
    {
        if (!string.IsNullOrWhiteSpace(category.Name))
        {
            category.Name = category.Name.Trim();
            category.Description = category.Description?.Trim();

            // 1. Kiểm tra không được trùng tên khi tạo mới
            bool isDuplicate = await _context.Categories
                .IgnoreQueryFilters()
                .AnyAsync(c => c.Name.ToLower() == category.Name.ToLower());

            if (isDuplicate)
            {
                ModelState.AddModelError("Name", "Tên danh mục này đã tồn tại trong hệ thống.");
            }
        }

        if (ModelState.IsValid)
        {
            category.CreatedAt = DateTime.Now;
            category.IsDeleted = false;
            _context.Add(category);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(category);
    }

    // GET: CATEGORYS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var category = await _context.Categories
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category == null)
        {
            return NotFound();
        }
        return View(category);
    }

    // POST: CATEGORYS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Name,Description,IsDeleted")] Category category)
    {
        if (id != category.Id)
        {
            return NotFound();
        }

        var existingCategory = await _context.Categories
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (existingCategory == null)
        {
            return NotFound();
        }

        if (!string.IsNullOrWhiteSpace(category.Name))
        {
            category.Name = category.Name.Trim();
            category.Description = category.Description?.Trim();

            // 2. Kiểm tra không được trùng tên với các danh mục khác khi chỉnh sửa
            bool isDuplicate = await _context.Categories
                .IgnoreQueryFilters()
                .AnyAsync(c => c.Id != category.Id && c.Name.ToLower() == category.Name.ToLower());

            if (isDuplicate)
            {
                ModelState.AddModelError("Name", "Tên danh mục này đã tồn tại trong hệ thống.");
            }
        }

        if (ModelState.IsValid)
        {
            try
            {
                // Cập nhật trực tiếp lên existingCategory để tránh xung đột EF Core Tracking
                existingCategory.Name = category.Name;
                existingCategory.Description = category.Description;
                existingCategory.IsDeleted = category.IsDeleted;

                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CategoryExists(category.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(category);
    }

    // GET: CATEGORYS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var category = await _context.Categories
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(m => m.Id == id);
        if (category == null)
        {
            return NotFound();
        }

        return View(category);
    }

    // POST: CATEGORYS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var category = await _context.Categories
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category == null)
        {
            return NotFound();
        }

        // 3. Nếu danh mục đang hoạt động (IsDeleted == false) và chuẩn bị xóa:
        // Kiểm tra xem có sản phẩm nào đang thuộc danh mục này không
        if (!category.IsDeleted)
        {
            bool hasProducts = await _context.Products
                .AnyAsync(p => p.CategoryId == id && !p.IsDeleted);

            if (hasProducts)
            {
                TempData["ErrorMessage"] = $"Không thể xóa danh mục \"{category.Name}\" vì vẫn còn sản phẩm thuộc danh mục này.";
                return RedirectToAction(nameof(Index));
            }
        }

        category.IsDeleted = !category.IsDeleted; // xóa mềm / khôi phục
        _context.Categories.Update(category);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = category.IsDeleted
            ? $"Đã xóa danh mục \"{category.Name}\"."
            : $"Đã khôi phục danh mục \"{category.Name}\".";

        return RedirectToAction(nameof(Index));
    }

    private bool CategoryExists(int? id)
    {
        return _context.Categories.IgnoreQueryFilters().Any(e => e.Id == id);
    }
}