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
        
        [Authorize]
        public async Task<IActionResult> Checkout() {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var cartItems = await _context.CartItems.Where(c => c.UserId == userId).Include(c => c.Product).ToListAsync();
            if (cartItems.Count == 0) {
                ModelState.AddModelError("", "Your cart is empty.");
                return RedirectToAction("Index");
            }
            foreach (var item in cartItems) {
                if (item.Quantity > item.Product.Stock) {
                    ModelState.AddModelError("", $"Not enough stock for {item.Product.Name}. Available: {item.Product.Stock}, Requested: {item.Quantity}");
                    return RedirectToAction("Index");
                }
            }
            var order = new Order {
                UserId = userId,
                CreatedAt = DateTime.Now,
                TotalAmount = cartItems.Sum(c => c.Quantity * c.Product.Price),
                OrderItems = cartItems.Select(c => new OrderItem {
                    ProductId = c.ProductId,
                    Quantity = c.Quantity,
                    Price = c.Product.Price
                }).ToList()
            };
            _context.Orders.Add(order);
            foreach (var item in cartItems) {
                item.Product.Stock -= item.Quantity;
                _context.Products.Update(item.Product);
            }
            _context.CartItems.RemoveRange(cartItems);
            await _context.SaveChangesAsync();
            return RedirectToAction("OrderConfirmation", new { orderId = order.Id });
        }
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeQuantity(int id, int quantity) {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var cartItem = await _context.CartItems.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
            if (cartItem != null) {
                cartItem.Quantity = quantity;
                _context.CartItems.Update(cartItem);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }   
        

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveFromCart(int id) {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var cartItem = await _context.CartItems.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
            if (cartItem != null) {
                _context.CartItems.Remove(cartItem);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int id, int quantity) {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if(userId != null && id >= 0 && quantity > 0) {

                var other = await _context.CartItems.FirstOrDefaultAsync(p => p.ProductId == id);
                var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);

                if (other != null) {
                    if(product != null && product.Stock < other.Quantity + quantity) {
                        ModelState.AddModelError("", "Không đủ số lượng sản phẩm trong kho.");
                        return RedirectToAction("Index", "Product", new { id = id });
                    }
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
