using Microsoft.AspNetCore.Mvc;
using EcoWebApp.Models;
using EcoWebApp.Data;
using Microsoft.EntityFrameworkCore;
namespace EcoWebApp.ViewComponents {
    public class FeaturedViewComponent : ViewComponent {
        private readonly ApplicationDbContext _context;
        public FeaturedViewComponent(ApplicationDbContext context) {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync() {
            var product = await _context.Products.Include(p => p.OrderItems).ThenInclude(o=>o.Order).OrderByDescending(p => p.OrderItems.Count()).Take(10).ToListAsync();
            return View(product);
        }
    }
}
