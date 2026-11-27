using EcoWebApp.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using EcoWebApp.Data;
using EcoWebApp.Models.DTOs;
using Microsoft.EntityFrameworkCore;
namespace EcoWebApp.Controllers {
    public class ProductController : Controller {
        private readonly ApplicationDbContext _context;
        public ProductController(ApplicationDbContext context) {
            _context = context;
        }
        [Route("/Product/{id}")]
        public async Task<IActionResult> Index(int id) {
            var product = await _context.Products.Include(p=>p.Category).AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
            if(product == null) {
                return Error();
            }
            var result = new ProductViewModel {
                Product = product,
                SameCategory = await _context.Products.Where(p => p.CategoryId == product.CategoryId).Take(10).AsNoTracking().ToListAsync()
            };
            return View(result);
        }
        



        public IActionResult Error() {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
