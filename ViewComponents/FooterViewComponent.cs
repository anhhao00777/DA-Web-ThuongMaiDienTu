using Microsoft.AspNetCore.Mvc;
using EcoWebApp.Models;
using EcoWebApp.Models.DTOs;
using EcoWebApp.Data;
using Microsoft.EntityFrameworkCore;

namespace EcoWebApp.ViewComponents {
    public class FooterViewComponent : ViewComponent {
        private readonly ApplicationDbContext _context;
        public FooterViewComponent(ApplicationDbContext context) {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync() {
            var categories = await _context.Categories.OrderBy(c => c.Name).Take(10).Include(c =>
                    c.Products.OrderByDescending(p => p.CreatedAt).Take(1)
            ).AsNoTracking().ToListAsync();

            var viewModel = new FooterViewModel {
                Categories = categories
            };
            
            return View(viewModel);
        }
    }
}
