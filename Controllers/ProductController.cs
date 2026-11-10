using EcoWebApp.Data;
using EcoWebApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace EcoWebApp.Controllers {
    public class ProductController : Controller {
        private readonly ApplicationDbContext _context;
        public ProductController(ApplicationDbContext context) {
            _context = context;
        }
        [Route("/Product/{id}")]
        public IActionResult Index(int id) {
            //var product = _context.Products.FirstOrDefault(p => p.Id == id);
            var product = new Product { Id = 1, Name = "Product 1", Description = "Description of Product 1", ImageUrl = "https://images5.alphacoders.com/134/thumbbig-1345122.webp", Price = 10.99m, CategoryId = 1, Category = new Category { Id = 1, Name = "Category 1" } };
            return View(product);
        }
    }
}
