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

        // Máy trạng thái 1 chiều (TM-13): Pending -> Shipping -> Completed hoặc -> Cancelled (không cho đi ngược)
        private static readonly Dictionary<string, List<string>> _allowedTransitions = new()
        {
            { "Pending",   new List<string> { "Shipping", "Cancelled" } },
            { "Shipping",  new List<string> { "Completed", "Cancelled" } },
            { "Completed", new List<string>() },
            { "Cancelled", new List<string>() }
        };

        public OrderController(ApplicationDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Order/Checkout?selectedIds=1&selectedIds=2&...
        [HttpGet]
        public async Task<IActionResult> Checkout([FromQuery] List<int>? selectedIds)
        {
            var user   = await _userManager.GetUserAsync(User);
            var userId = user?.Id;

            var query = _context.CartItems
                .Include(c => c.Product)
                .Where(c => c.UserId == userId);

            List<CartItem> cartItems;
            List<int> resolvedSelectedIds;

            if (selectedIds != null && selectedIds.Any())
            {
                cartItems = await query
                    .Where(c => selectedIds.Contains(c.Id))
                    .ToListAsync();
                resolvedSelectedIds = selectedIds;
            }
            else
            {
                cartItems = await query.ToListAsync();
                resolvedSelectedIds = cartItems.Select(c => c.Id).ToList();
            }

            if (!cartItems.Any())
            {
                TempData["ErrorMessage"] = "Vui lòng chọn ít nhất một sản phẩm để đặt hàng.";
                return RedirectToAction("Index", "Cart");
            }

            var vm = new CheckoutViewModel
            {
                ShippingInfo = new ShippingDto
                {
                    CustomerName = user?.FullName ?? string.Empty,
                    PhoneNumber  = user?.Phone    ?? string.Empty,
                    Address      = user?.Address  ?? string.Empty
                },
                CartItems   = cartItems,
                SelectedIds = resolvedSelectedIds
            };

            return View(vm);
        }

        // POST: /Order/ProcessCheckout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessCheckout(CheckoutViewModel vm)
        {
            var shippingInfo = vm.ShippingInfo;
            var selectedIds  = vm.SelectedIds ?? new List<int>();

            // Chỉ giữ lỗi validation của ShippingInfo
            var keysToRemove = ModelState.Keys
                .Where(k => !k.StartsWith("ShippingInfo") && k != string.Empty)
                .ToList();
            foreach (var key in keysToRemove)
                ModelState.Remove(key);

            if (!ModelState.IsValid)
            {
                await ReloadCartItemsForVm(vm, selectedIds);
                return View("Checkout", vm);
            }

            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Challenge();

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var query = _context.CartItems
                    .Include(c => c.Product)
                    .Where(c => c.UserId == userId);

                List<CartItem> cartItems;
                if (selectedIds.Any())
                    cartItems = await query.Where(c => selectedIds.Contains(c.Id)).ToListAsync();
                else
                    cartItems = await query.ToListAsync();

                if (!cartItems.Any())
                {
                    ModelState.AddModelError(string.Empty, "Giỏ hàng của bạn đang trống hoặc các sản phẩm đã bị xóa.");
                    await ReloadCartItemsForVm(vm, selectedIds);
                    return View("Checkout", vm);
                }

                decimal totalAmount = 0;
                var orderItems = new List<OrderItem>();

                foreach (var item in cartItems)
                {
                    if (item.Product == null)
                    {
                        await transaction.RollbackAsync();
                        ModelState.AddModelError(string.Empty, "Một sản phẩm trong giỏ hàng không còn tồn tại.");
                        await ReloadCartItemsForVm(vm, selectedIds);
                        return View("Checkout", vm);
                    }

                    if (item.Product.Stock < item.Quantity)
                    {
                        await transaction.RollbackAsync();
                        ModelState.AddModelError(string.Empty,
                            $"Sản phẩm \"{item.Product.Name}\" chỉ còn {item.Product.Stock} trong kho.");
                        await ReloadCartItemsForVm(vm, selectedIds);
                        return View("Checkout", vm);
                    }

                    totalAmount += item.Quantity * item.Product.Price;
                    orderItems.Add(new OrderItem
                    {
                        ProductId = item.ProductId,
                        Quantity  = item.Quantity,
                        Price     = item.Product.Price
                    });
                    item.Product.Stock -= item.Quantity;
                }

                var newOrder = new Order
                {
                    UserId       = userId,
                    CustomerName = shippingInfo.CustomerName,
                    Address      = shippingInfo.Address,
                    Phone        = shippingInfo.PhoneNumber,
                    Note         = shippingInfo.Note,
                    TotalAmount  = totalAmount,
                    Status       = "Pending",
                    CreatedAt    = DateTime.UtcNow,
                    OrderItems   = orderItems
                };

                await _context.Orders.AddAsync(newOrder);
                _context.CartItems.RemoveRange(cartItems);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return RedirectToAction("Success", new { orderId = newOrder.Id });
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                ModelState.AddModelError(string.Empty, "Đã xảy ra lỗi hệ thống khi đặt hàng. Vui lòng thử lại.");
                await ReloadCartItemsForVm(vm, selectedIds);
                return View("Checkout", vm);
            }
        }

        // GET: /Order/Success?orderId=X
        [HttpGet]
        public IActionResult Success(int orderId)
        {
            ViewBag.OrderId = orderId;
            return View();
        }
           private async Task ReloadCartItemsForVm(CheckoutViewModel vm, List<int> selectedIds)
        {
            var userId = _userManager.GetUserId(User);
            var query  = _context.CartItems.Include(c => c.Product).Where(c => c.UserId == userId);

            vm.CartItems   = selectedIds.Any()
                ? await query.Where(c => selectedIds.Contains(c.Id)).ToListAsync()
                : await query.ToListAsync();
            vm.SelectedIds = selectedIds;
        }
    }
}