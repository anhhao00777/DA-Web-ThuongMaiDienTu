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
        private static readonly Dictionary<byte, List<byte>> _allowedTransitions = new()
        {
            { (byte)OrderStatus.Pending,   new List<byte> { (byte)OrderStatus.Shipping, (byte)OrderStatus.Cancelled } },
            { (byte)OrderStatus.Shipping,  new List<byte> { (byte)OrderStatus.Completed, (byte)OrderStatus.Cancelled } },
            { (byte)OrderStatus.Completed, new List<byte>() },
            { (byte)OrderStatus.Cancelled, new List<byte>() }
        };

        public OrderController(ApplicationDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // POST: /Order/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(List<int>? selectedIds)
        {
            var user   = await _userManager.GetUserAsync(User);
            var userId = user?.Id;

            if (selectedIds == null || !selectedIds.Any())
            {
                TempData["Error"] = "Vui lòng chọn ít nhất một sản phẩm từ giỏ hàng để đặt hàng.";
                return RedirectToAction("Index", "Cart");
            }

            var cartItems = await _context.CartItems
                .Include(c => c.Product)
                .Where(c => c.UserId == userId && selectedIds.Contains(c.Id))
                .ToListAsync();

            if (!cartItems.Any())
            {
                TempData["Error"] = "Vui lòng chọn ít nhất một sản phẩm hợp lệ để đặt hàng.";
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
                SelectedIds = cartItems.Select(c => c.Id).ToList()
            };

            return View(vm);
        }
        // POST: /Order/ProcessCheckout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessCheckout(CheckoutViewModel vm, Dictionary<int, int>? quantities, Dictionary<int, decimal>? prices)
        {
            var shippingInfo = vm.ShippingInfo;
            var selectedIds  = vm.SelectedIds ?? new List<int>();

            // Chỉ giữ lỗi validation của ShippingInfo
            var keysToRemove = ModelState.Keys
                .Where(k => !k.StartsWith("ShippingInfo") && k != string.Empty)
                .ToList();
            foreach (var key in keysToRemove)
                ModelState.Remove(key);

            if (!selectedIds.Any())
            {
                TempData["Error"] = "Vui lòng chọn ít nhất một sản phẩm từ giỏ hàng để đặt hàng.";
                return RedirectToAction("Index", "Cart");
            }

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
                    .Where(c => c.UserId == userId && selectedIds.Contains(c.Id));

                var cartItems = await query.ToListAsync();

                // 👉 THÊM ĐOẠN NÀY ĐỂ BẮT LỖI XUNG ĐỘT:
                if (quantities != null && cartItems.Any(c => quantities.ContainsKey(c.Id) && quantities[c.Id] != c.Quantity))
                {
                    ModelState.AddModelError(string.Empty, "Số lượng giỏ hàng đã thay đổi trên thiết bị khác. Vui lòng kiểm tra lại trước khi đặt.");
                    await ReloadCartItemsForVm(vm, selectedIds);
                    return View("Checkout", vm);
                }
                
                //KTRA THAY ĐỔI GIÁ SẢN PHẨM TRONG
              // 👉 SỬA LẠI THÀNH DẤU && (VÀ):
if (prices != null && cartItems.Any(c => c.Product != null && prices.ContainsKey(c.Id) && prices[c.Id] != c.Product.Price))
{
    ModelState.AddModelError(string.Empty, "Giá của một số sản phẩm đã thay đổi. Vui lòng kiểm tra lại đơn hàng trước khi xác nhận đặt.");
    await ReloadCartItemsForVm(vm, selectedIds);
    return View("Checkout", vm);
}

                if (!cartItems.Any())
                {
                    ModelState.AddModelError(string.Empty, "Các sản phẩm đã chọn không còn trong giỏ hàng.");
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
                    Status       = (byte)OrderStatus.Pending,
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

//Đơn hàng của người dùng
        // GET: /Order/MyOrders
        [HttpGet]
        public async Task<IActionResult> MyOrders()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Challenge();

            var orders = await _context.Orders
                .Where(o => o.UserId == userId)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return View(orders);
        }

        // GET: /Order/Details/{id}
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Challenge();

            var order = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound();

            if (order.UserId != userId)
                return Forbid();

            return View(order);
        }

        // POST: /Order/CancelOrder/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelOrder(int id)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
                return Challenge();

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var order = await _context.Orders
                    .Include(o => o.OrderItems)
                        .ThenInclude(oi => oi.Product)
                    .FirstOrDefaultAsync(o => o.Id == id);

                if (order == null)
                    return NotFound();

                if (order.UserId != userId)
                    return Forbid();

                if (order.Status != (byte)OrderStatus.Pending)
                {
                    TempData["Error"] = "Chỉ có thể hủy đơn hàng khi đang ở trạng thái Chờ xác nhận.";
                    return RedirectToAction(nameof(Details), new { id });
                }

                order.Status = (byte)OrderStatus.Cancelled;
                foreach (var item in order.OrderItems)
                {
                    if (item.Product != null)
                    {
                        item.Product.Stock += item.Quantity;
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["Success"] = $"Đã hủy đơn hàng #{order.Id} và hoàn trả số lượng tồn kho.";
            }
            catch
            {
                await transaction.RollbackAsync();
                TempData["Error"] = "Đã xảy ra lỗi khi hủy đơn hàng. Vui lòng thử lại.";
            }

            return RedirectToAction(nameof(MyOrders));
        }

        private async Task ReloadCartItemsForVm(CheckoutViewModel vm, List<int> selectedIds)
        {
            var userId = _userManager.GetUserId(User);
            var query  = _context.CartItems.Include(c => c.Product).Where(c => c.UserId == userId);

            vm.CartItems   = selectedIds.Any()
                ? await query.Where(c => selectedIds.Contains(c.Id)).ToListAsync()
                : new List<CartItem>();
            vm.SelectedIds = selectedIds;
        }
    }
}