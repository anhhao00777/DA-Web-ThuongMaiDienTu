using EcoWebApp.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace EcoWebApp.Controllers {
    public class HomeController : Controller {
        public IActionResult Index() {
            List<Product> product = new List<Product> {
                new Product { Id = 1, Name = "Product 1", Description = "Description of Product 1", ImageUrl="https://images5.alphacoders.com/134/thumbbig-1345122.webp", Price = 10.99m, CategoryId = 1, Category = new Category { Id = 1, Name = "Category 1" } },
                new Product { Id = 2, Name = "Product 2", Description = "Description of Product 2", ImageUrl="https://images5.alphacoders.com/134/thumbbig-1345122.webp", Price = 19.99m, CategoryId = 2, Category = new Category { Id = 2, Name = "Category 2" } },
                new Product { Id = 3, Name = "Product 3", Description = "Description of Product 3", ImageUrl="https://images5.alphacoders.com/134/thumbbig-1345122.webp", Price = 5.99m, CategoryId = 3, Category = new Category { Id = 3, Name = "Category 3" } }
            };
            return View(product);
        }

        public IActionResult Privacy() {
            return View();
        }
        public IActionResult Category() {
            return View();
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
