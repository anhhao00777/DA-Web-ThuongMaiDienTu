using EcoWebApp.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using EcoWebApp.Data;
using Microsoft.EntityFrameworkCore;
namespace EcoWebApp.Controllers {
    public class ProductController : Controller {
        private readonly ApplicationDbContext _context;
        public ProductController(ApplicationDbContext context) {
            _context = context;
        }
        [Route("/Product/{id}")]
        public IActionResult Index(int id) {
            var product = _context.Products.FirstOrDefault(p => p.Id == id);
            if(product == null) {
                return Error();
            }
            return View(product);
        }




        public IActionResult Error() {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
