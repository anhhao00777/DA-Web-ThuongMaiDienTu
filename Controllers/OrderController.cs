using EcoWebApp.Data;
using EcoWebApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcoWebApp.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;

        public OrderController(ApplicationDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            // Lấy thông tin user hiện tại để điền sẵn vào form nếu có
            var user = await _userManager.GetUserAsync(User);
            var shippingDto = new ShippingDto
            {
                CustomerName = user?.FullName ?? string.Empty,
                PhoneNumber = user?.Phone ?? string.Empty,
                Address = user?.Address ?? string.Empty
            };

            return View(shippingDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessCheckout(ShippingDto shippingInfo)
        {
            if (!ModelState.IsValid)
            {
                return View("Checkout", shippingInfo);
            }

            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return Challenge();
            }

            // ==========================================
            // BẮT ĐẦU TRANSACTION TRỰC TIẾP TRONG CONTROLLER
            // ==========================================
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // 1. Đọc giỏ hàng (Cart) và danh sách sản phẩm (CartItems)
                var cartItems = await _context.CartItems
                    .Include(c => c.Product)
                    .Where(c => c.UserId == userId)
                    .ToListAsync();

                if (!cartItems.Any())
                {
                    ModelState.AddModelError("", "Giỏ hàng của bạn đang trống.");
                    return View("Checkout", shippingInfo);
                }

                decimal totalAmount = 0;
                var orderItems = new List<OrderItem>();

                // 2. Kiểm tra tồn kho & Chuẩn bị Order_Items
                foreach (var item in cartItems)
                {
                    if (item.Product == null)
                    {
                        await transaction.RollbackAsync();
                        ModelState.AddModelError("", "Sản phẩm không hợp lệ hoặc đã bị xóa.");
                        return View("Checkout", shippingInfo);
                    }

                    if (item.Product.Stock < item.Quantity)
                    {
                        // Kho không đủ -> Hủy transaction ngay lập tức
                        await transaction.RollbackAsync();
                        ModelState.AddModelError("", $"Sản phẩm '{item.Product.Name}' chỉ còn {item.Product.Stock} trong kho.");
                        return View("Checkout", shippingInfo);
                    }

                    // Tính tổng tiền
                    totalAmount += item.Quantity * item.Product.Price;

                    // Tạo OrderItem
                    orderItems.Add(new OrderItem
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        Price = item.Product.Price
                    });

                    // Trừ kho
                    item.Product.Stock -= item.Quantity;
                }

                // 3. Tạo đơn hàng mới
                var newOrder = new Order
                {
                    UserId = userId,
                    CustomerName = shippingInfo.CustomerName,
                    Address = shippingInfo.Address,
                    Phone = shippingInfo.PhoneNumber,
                    Note = shippingInfo.Note,
                    TotalAmount = totalAmount,
                    Status = "Pending",
                    CreatedAt = DateTime.UtcNow,
                    OrderItems = orderItems
                };

                await _context.Orders.AddAsync(newOrder);
                _context.CartItems.RemoveRange(cartItems); // Xóa giỏ hàng sau khi đặt thành công
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // Đặt hàng thành công -> Chuyển hướng tới trang thông báo
                return RedirectToAction("Success", new { orderId = newOrder.Id });
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                ModelState.AddModelError("", "Đã xảy ra lỗi hệ thống khi đặt hàng. Vui lòng thử lại.");
                return View("Checkout", shippingInfo);
            }
        }

        [HttpGet]
        public IActionResult Success(int orderId)
        {
            ViewBag.OrderId = orderId;
            return View();
        }
    }
}
