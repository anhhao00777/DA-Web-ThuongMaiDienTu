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
            //var product = await _context.Products.Include(p => p.OrderItems).ThenInclude(o=>o.Order).OrderByDescending(p => p.OrderItems.Count()).Take(10).ToListAsync();

            var topProducts = await _context.Products
                .Select(p => new {
                    Product = p,
                    TotalSold = p.OrderItems
                        .Where(oi => oi.Order.Status ==(byte) OrderStatus.Completed)
                        .Sum(oi => (int?)oi.Quantity) ?? 0
                })
                .Where(x => x.TotalSold > 0)
                .OrderByDescending(x => x.TotalSold)
                .Select(x => x.Product)
                .Take(15)
                .ToListAsync();

            return View(topProducts);
        }
    }
}
