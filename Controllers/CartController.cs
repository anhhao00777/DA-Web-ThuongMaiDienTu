using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EcoWebApp.Data;
using EcoWebApp.Models;
using Microsoft.EntityFrameworkCore;

namespace EcoWebApp.Controllers {
    public class CartController : Controller {
        private readonly ApplicationDbContext _context;
        public CartController(ApplicationDbContext context) {
            _context = context;
        }
        [Authorize]
        public async Task<IActionResult> Index() {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var cartItems = await _context.CartItems.Where(c => c.UserId == userId).Include(c => c.Product).ToListAsync();
            return View(cartItems);
        }


        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int id, int quantity) {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if(userId != null && id >= 0 && quantity > 0) {
                var other = _context.CartItems.FirstOrDefault(p => p.ProductId == id);
                if (other != null) {
                    other.Quantity += quantity;
                    _context.CartItems.Update(other);
                    await _context.SaveChangesAsync();
                } else {
                    var cartItem = new CartItem {
                        UserId = userId,
                        ProductId = id,
                        Quantity = quantity
                    };

                    _context.CartItems.Add(cartItem);
                    await _context.SaveChangesAsync();
                }

                return RedirectToAction("Index", "Cart");
            }

            return Unauthorized();

        }
    }
}
