using EcoWebApp.Data;
using EcoWebApp.Models;
using EcoWebApp.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace EcoWebApp.Controllers {
    public class CategoryController : Controller {
        private readonly ApplicationDbContext _context;
        public CategoryController(ApplicationDbContext context) {
            _context = context;
        }
        [Route("/Category/")]
        public async Task<IActionResult> List() {

            var categories = await _context.Categories.OrderBy(c => c.Name).Include(c=>c.Products).AsNoTracking().ToListAsync();
            return View(categories);
        }

        [Route("/Category/Show/{id}")]
        public async Task<IActionResult> Index(int id, int page = 1) {
            var products = _context.Products.Where(p => p.CategoryId == id);

            var paginatedProducts = await PaginatedList<Product>.CreateAsync(
                products.Include(p => p.Category).AsNoTracking(),
                page,
                15);

            var pageControl = new PageControlViewModel {
                TotalPages = paginatedProducts.TotalPages,
                CurrentPage = page,
                Controller = "Category",
                Action = "Show"
            };
            pageControl.Routes["id"] = id.ToString();
            pageControl.Routes["page"] = page.ToString();
            var category = await _context.Categories.Where(c => c.Id == id).FirstOrDefaultAsync();
            var viewModel = new CategoriesViewModel {
                PageControl = pageControl,
                Products = [.. paginatedProducts],
                CategoryName  = category?.Name ?? ""
            };
            return View(viewModel);
        }
    }
}
