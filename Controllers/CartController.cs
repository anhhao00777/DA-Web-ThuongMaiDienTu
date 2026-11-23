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
            var cartItems = await _context.CartItems
                .Where(c => c.UserId == userId)
                .Include(c => c.Product)
                .ToListAsync();
            return View(cartItems);
        }

        [Authorize]
        public async Task<IActionResult> Checkout() {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var cartItems = await _context.CartItems
                .Where(c => c.UserId == userId)
                .Include(c => c.Product)
                .ToListAsync();
            if (cartItems.Count == 0) {
                TempData["Error"] = "Giỏ hàng của bạn đang trống.";
                return RedirectToAction("Index");
            }
            foreach (var item in cartItems) {
                if (item.Product == null || item.Quantity > item.Product.Stock) {
                    TempData["Error"] = $"Sản phẩm {item.Product?.Name} không đủ tồn kho (Còn lại: {item.Product?.Stock ?? 0}).";
                    return RedirectToAction("Index");
                }
            }
            var order = new Order {
                UserId = userId!,
                CreatedAt = DateTime.Now,
                TotalAmount = cartItems.Sum(c => c.Quantity * c.Product!.Price),
                OrderItems = cartItems.Select(c => new OrderItem {
                    ProductId = c.ProductId,
                    Quantity = c.Quantity,
                    Price = c.Product!.Price
                }).ToList()
            };
            _context.Orders.Add(order);
            foreach (var item in cartItems) {
                item.Product!.Stock -= item.Quantity;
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
            var cartItem = await _context.CartItems
                .Include(c => c.Product)
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (cartItem != null) {
                if (quantity <= 0) {
                    _context.CartItems.Remove(cartItem);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Đã xóa sản phẩm khỏi giỏ hàng.";
                    return RedirectToAction("Index");
                }

                if (cartItem.Product != null && quantity > cartItem.Product.Stock) {
                    TempData["Error"] = $"Số lượng vượt quá tồn kho! '{cartItem.Product.Name}' chỉ còn {cartItem.Product.Stock} sản phẩm.";
                    return RedirectToAction("Index");
                }

                cartItem.Quantity = quantity;
                _context.CartItems.Update(cartItem);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Đã cập nhật số lượng.";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveFromCart(int id) {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var cartItem = await _context.CartItems
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

            if (cartItem != null) {
                _context.CartItems.Remove(cartItem);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Đã xóa sản phẩm khỏi giỏ hàng.";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int id, int quantity = 1) {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (userId != null && id > 0 && quantity > 0) {
                var product = await _context.Products
                    .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted && p.IsActive);

                if (product == null) {
                    return NotFound();
                }

                var existingItem = await _context.CartItems
                    .FirstOrDefaultAsync(p => p.ProductId == id && p.UserId == userId);

                if (existingItem != null) {
                    if (product.Stock < existingItem.Quantity + quantity) {
                        TempData["Error"] = $"Không đủ số lượng trong kho (Tối đa: {product.Stock}).";
                        return RedirectToAction("Index", "Product", new { id = id });
                    }
                    existingItem.Quantity += quantity;
                    _context.CartItems.Update(existingItem);
                } else {
                    if (product.Stock < quantity) {
                        TempData["Error"] = $"Không đủ số lượng trong kho (Tối đa: {product.Stock}).";
                        return RedirectToAction("Index", "Product", new { id = id });
                    }
                    var cartItem = new CartItem {
                        UserId = userId,
                        ProductId = id,
                        Quantity = quantity
                    };
                    _context.CartItems.Add(cartItem);
                }

                await _context.SaveChangesAsync();
                TempData["addCart"] = "Đã Thêm Vào Giỏ Hàng";
                return RedirectToAction("Index", "Product", new{ id});
            }

            return Unauthorized();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BuyNow(int id, int quantity = 1) {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (userId != null && id > 0 && quantity > 0) {
                var product = await _context.Products
                    .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted && p.IsActive);

                if (product == null) {
                    return NotFound();
                }

                var existingItem = await _context.CartItems
                    .FirstOrDefaultAsync(p => p.ProductId == id && p.UserId == userId);

                    if (product.Stock < quantity) {
                        TempData["Error"] = $"Không đủ số lượng trong kho (Tối đa: {product.Stock}).";
                        return RedirectToAction("Index", "Product", new { id = id });
                    }
                    var cartItem = new CartItem {
                        UserId = userId,
                        ProductId = id,
                        Quantity = quantity
                    };
                    _context.CartItems.Add(cartItem);

                await _context.SaveChangesAsync();

                return RedirectToAction("Checkout", "Order", new { selectedIds = cartItem.Id });
            }

            return Unauthorized();
        }
    }
}