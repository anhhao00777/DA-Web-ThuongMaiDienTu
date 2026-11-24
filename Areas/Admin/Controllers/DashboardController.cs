using EcoWebApp.Data;
using EcoWebApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcoWebApp.Areas.Admin.Controllers {
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller {

        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;

        public DashboardController(ApplicationDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index() {
            
            var totalUsers = await _userManager.Users.CountAsync();
            var totalProducts = await _context.Products.CountAsync();
            var totalCategories = await _context.Categories.CountAsync();
            var listOrder = await _context.Orders.ToListAsync();

            //var orderStats = await _context.Orders
            //    .Select(x => x.TotalAmount)
            //    .GroupBy(_ => true)
            //    .Select(g => new
            //    {
            //        TotalOrders = g.Count(),
            //        TotalMoney = g.Sum()
            //    })
            //    .FirstOrDefaultAsync();
            
            ViewBag.TotalUsers = totalUsers;
            ViewBag.TotalProducts = totalProducts;
            ViewBag.TotalCategories = totalCategories;
            ViewBag.TotalOrders = listOrder.Count();
            ViewBag.TotalMoney = listOrder.Where(e => e.Status == (byte)OrderStatus.Completed).Sum(x => x.TotalAmount);
            return View();
        }
    }
}