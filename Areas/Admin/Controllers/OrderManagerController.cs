using EcoWebApp.Data;
using EcoWebApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcoWebApp.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class OrderManagerController : Controller
    {
        // ==========================================
        // TM-13: QUẢN LÝ ĐƠN HÀNG & MÁY TRẠNG THÁI
        // ==========================================

        private readonly ApplicationDbContext _context;

        private static readonly Dictionary<byte, List<byte>> _allowedTransitions = new()
        {
            { (byte)OrderStatus.Pending,   new List<byte> { (byte)OrderStatus.Shipping, (byte)OrderStatus.Cancelled } },
            { (byte)OrderStatus.Shipping,  new List<byte> { (byte)OrderStatus.Completed, (byte)OrderStatus.Cancelled } },
            { (byte)OrderStatus.Completed, new List<byte>() },
            { (byte)OrderStatus.Cancelled, new List<byte>() }
        };

        public OrderManagerController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Admin/Orders?status=0
        [HttpGet("/Admin/Orders")]
        [HttpGet("/Admin/OrderManager")]
        public async Task<IActionResult> Manage(byte? status)
        {
            var query = _context.Orders
                .Include(o => o.OrderItems!)
                    .ThenInclude(oi => oi.Product)
                .AsQueryable();

            if (status.HasValue && _allowedTransitions.ContainsKey(status.Value))
            {
                query = query.Where(o => o.Status == status.Value);
            }

            // Sắp xếp đơn hàng theo thời gian sớm nhất (FIFO - đơn đặt trước xử lý trước)
            var orders = await query
                .OrderBy(o => o.CreatedAt)
                .ToListAsync();

            // Tổng số lượng đơn hàng theo thời gian (Hôm nay & Tháng này)
            var now = DateTime.UtcNow;
            var startOfToday = now.Date;
            var startOfMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);

            ViewBag.TodayOrdersCount = await _context.Orders.CountAsync(o => o.CreatedAt >= startOfToday);
            ViewBag.MonthOrdersCount = await _context.Orders.CountAsync(o => o.CreatedAt >= startOfMonth);
            ViewBag.AllOrdersCount = await _context.Orders.CountAsync();

            ViewBag.CurrentStatus = status;
            ViewBag.AllowedTransitions = _allowedTransitions;
            return View("~/Areas/Admin/Views/OrderManager/Manage.cshtml", orders);
        }

        // POST: /Admin/Order/UpdateStatus hoặc /Admin/OrderManager/UpdateStatus
        [HttpPost("/Admin/Order/UpdateStatus")]
        [HttpPost("/Admin/OrderManager/UpdateStatus")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, byte newStatus, byte? returnStatus)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems!)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                TempData["Error"] = $"Không tìm thấy đơn hàng #{id}.";
                return RedirectToAction(nameof(Manage), new { status = returnStatus });
            }

            // Chặn chuyển trạng thái ngược hoặc nhảy cóc
            if (!CanTransition(order.Status, newStatus))
            {
                TempData["Error"] = $"Thao tác bị từ chối: Không thể chuyển đơn #{order.Id} từ \"{GetStatusText(order.Status)}\" sang \"{GetStatusText(newStatus)}\".";
                return RedirectToAction(nameof(Manage), new { status = returnStatus });
            }

            // Hoàn trả tồn kho nếu hủy đơn
            if (newStatus == (byte)OrderStatus.Cancelled && order.OrderItems != null)
            {
                foreach (var item in order.OrderItems)
                {
                    if (item.Product != null)
                    {
                        item.Product.Stock += item.Quantity;
                    }
                }
            }

            order.Status = newStatus;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Đã cập nhật đơn hàng #{order.Id} sang \"{GetStatusText(newStatus)}\".";
            return RedirectToAction(nameof(Manage), new { status = returnStatus });
        }

        // ---- Helpers ----
        private static bool CanTransition(byte currentStatus, byte nextStatus)
        {
            return _allowedTransitions.TryGetValue(currentStatus, out var validNext)
                   && validNext.Contains(nextStatus);
        }

        private static string GetStatusText(byte status) => (OrderStatus)status switch
        {
            OrderStatus.Pending   => "Chờ xác nhận",
            OrderStatus.Shipping  => "Đang giao",
            OrderStatus.Completed => "Hoàn thành",
            OrderStatus.Cancelled => "Đã hủy",
            _                     => "Không xác định"
        };
    }
}