using EcoWebApp.Data;
using EcoWebApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
namespace EcoWebApp.ViewComponents {
    public class NavbarViewComponent : ViewComponent {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;
        public NavbarViewComponent(ApplicationDbContext ctx, UserManager<User> userManager) {
            _context = ctx;
            _userManager = userManager;
        }
        public async Task<IViewComponentResult> InvokeAsync() {
            var user = await _userManager.GetUserAsync((ClaimsPrincipal)User);
            ViewBag.CartCount = 0;
            if (user == null) {
                return View();
            }
            int cart_count = _context.CartItems.Include(c=>c.Product).Where(p => p.UserId == user.Id && !p.Product.IsDeleted).Count();
            ViewBag.CartCount = cart_count;
            return View();
        }
    }
}
