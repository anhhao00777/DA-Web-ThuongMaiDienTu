using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EcoWebApp.Models;
using EcoWebApp.Services;

namespace EcoWebApp.Controllers
{
    [Authorize(Roles = "admin")]
    [Route("admin/categories")]
    public class AdminCategoriesController : Controller
    {
        private readonly ICategoryService _categoryService;

        public AdminCategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // GET: /admin/categories
        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var categories = await _categoryService.GetAllAsync();
            return View(categories);
        }

        // GET: /admin/categories/create
        [HttpGet("create")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: /admin/categories/create
        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category model)
        {
            if (string.IsNullOrWhiteSpace(model.Name))
            {
                ModelState.AddModelError(nameof(model.Name), "Tên danh mục không được để trống.");
            }
            else if (model.Name.Trim().Length > 100)
            {
                ModelState.AddModelError(nameof(model.Name), "Tên danh mục không được vượt quá 100 ký tự.");
            }

            if (!string.IsNullOrEmpty(model.Description) && model.Description.Length > 500)
            {
                ModelState.AddModelError(nameof(model.Description), "Mô tả không được vượt quá 500 ký tự.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _categoryService.CreateAsync(model);
            if (!result.Success)
            {
                ModelState.AddModelError(nameof(model.Name), result.ErrorMessage);
                return View(model);
            }

            TempData["SuccessMessage"] = "Thêm danh mục mới thành công!";
            return RedirectToAction(nameof(Index));
        }

        // GET: /admin/categories/edit/5
        [HttpGet("edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);
            if (category == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy danh mục.";
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // POST: /admin/categories/edit/5
        [HttpPost("edit/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Category model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (string.IsNullOrWhiteSpace(model.Name))
            {
                ModelState.AddModelError(nameof(model.Name), "Tên danh mục không được để trống.");
            }
            else if (model.Name.Trim().Length > 100)
            {
                ModelState.AddModelError(nameof(model.Name), "Tên danh mục không được vượt quá 100 ký tự.");
            }

            if (!string.IsNullOrEmpty(model.Description) && model.Description.Length > 500)
            {
                ModelState.AddModelError(nameof(model.Description), "Mô tả không được vượt quá 500 ký tự.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _categoryService.UpdateAsync(model);
            if (!result.Success)
            {
                ModelState.AddModelError(nameof(model.Name), result.ErrorMessage);
                return View(model);
            }

            TempData["SuccessMessage"] = "Cập nhật danh mục thành công!";
            return RedirectToAction(nameof(Index));
        }

        // POST: /admin/categories/delete/5
        [HttpPost("delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _categoryService.DeleteAsync(id);
            if (!result.Success)
            {
                TempData["ErrorMessage"] = result.ErrorMessage;
            }
            else
            {
                TempData["SuccessMessage"] = "Đã xóa danh mục thành công!";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}