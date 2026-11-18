using Microsoft.AspNetCore.Mvc;
using EcoWebApp.Data;
using EcoWebApp.Models;
using Microsoft.EntityFrameworkCore;
namespace EcoWebApp.ViewComponents {
    public class LeftbarViewComponent : ViewComponent {
        private readonly ApplicationDbContext _context;
        public LeftbarViewComponent(ApplicationDbContext context) {
            _context = context;
        }
        public async Task<IViewComponentResult> InvokeAsync() {
            var categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();
            return View(categories);
        }
    }
}
