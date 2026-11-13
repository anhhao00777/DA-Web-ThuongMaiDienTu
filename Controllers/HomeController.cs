using EcoWebApp.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using EcoWebApp.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
namespace EcoWebApp.Controllers {
    public class HomeController : Controller {
        private readonly ApplicationDbContext _context;
        public HomeController(ApplicationDbContext context) {
            _context = context;
        }
        public async Task<IActionResult> Index() {
            var products = await _context.Products.Where(p => (p.Stock > 0)).OrderBy(p => p.CreatedAt).Take(15).ToListAsync();
            return View(products);
        }

        public IActionResult Privacy() {
            return View();
        }
        [Authorize]
        [HttpGet]
        public IActionResult Profile() {
            var user = _context.Users.FirstOrDefault(u => u.UserName == User.Identity.Name);
            if(user == null) {
                return RedirectToAction("Index");
            }
            var userInput = new UserInput {
                FullName = user.FullName,
                Phone = user.Phone,
                Address = user.Address
            };
            return View(userInput);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(UserInput userInput) {
            if (!ModelState.IsValid) {
                return View(userInput);
            }

            var user = _context.Users.FirstOrDefault(u => u.UserName == User.Identity.Name);
            if (user == null) {
                return RedirectToAction("Index");
            }

            user.FullName = userInput.FullName;
            user.Phone = userInput.Phone;
            user.Address = userInput.Address;

            _context.Update(user);
            await _context.SaveChangesAsync();

            ViewBag.Message = "Cập nhật thông tin thành công!";

            return View(userInput);
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
