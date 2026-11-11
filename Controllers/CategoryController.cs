using Microsoft.AspNetCore.Mvc;
using EcoWebApp.Data;
using Microsoft.EntityFrameworkCore;
namespace EcoWebApp.Controllers {
    public class CategoryController : Controller {
        private readonly ApplicationDbContext _context;
        public CategoryController(ApplicationDbContext context) {
            _context = context;
        }
        [Route("/Category/")]
        public async Task<IActionResult> List() {

            var categories = await _context.Categories.OrderBy(c => c.Name).Include(c=>c.Products).ToListAsync();
            return View(categories);
        }
        [Route("/Category/{id}")]
        public async Task<IActionResult> Index(int id) {
            var products = await _context.Products.Where(p => p.CategoryId == id).Include(p => p.Category).ToArrayAsync();
            ViewBag.CategoryName = products.FirstOrDefault()?.Category?.Name ?? "Unknown Category";
            return View(products);
        }
    }
}
