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

        private static readonly Dictionary<string, List<string>> _allowedTransitions = new()
        {
            { "Pending",   new List<string> { "Shipping", "Cancelled" } },
            { "Shipping",  new List<string> { "Completed", "Cancelled" } },
            { "Completed", new List<string>() },
            { "Cancelled", new List<string>() }
        };

        public OrderManagerController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Admin/Orders?status=Pending
        [HttpGet("/Admin/Orders")]
        [HttpGet("/Admin/OrderManager")]
        public async Task<IActionResult> Manage(string? status)
        {
            var query = _context.Orders
                .Include(o => o.OrderItems!)
                    .ThenInclude(oi => oi.Product)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status) && _allowedTransitions.ContainsKey(status))
            {
                query = query.Where(o => o.Status == status);
            }

            var orders = await query
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            ViewBag.CurrentStatus = status;
            ViewBag.AllowedTransitions = _allowedTransitions;
            return View("~/Areas/Admin/Views/OrderManager/Manage.cshtml", orders);
        }

        // POST: /Admin/Order/UpdateStatus hoặc /Admin/OrderManager/UpdateStatus
        [HttpPost("/Admin/Order/UpdateStatus")]
        [HttpPost("/Admin/OrderManager/UpdateStatus")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string newStatus, string? returnStatus)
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
            if (newStatus == "Cancelled" && order.OrderItems != null)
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
        private static bool CanTransition(string? currentStatus, string? nextStatus)
        {
            if (string.IsNullOrWhiteSpace(currentStatus) || string.IsNullOrWhiteSpace(nextStatus))
                return false;

            return _allowedTransitions.TryGetValue(currentStatus, out var validNext)
                   && validNext.Contains(nextStatus);
        }

        private static string GetStatusText(string? status) => status switch
        {
            "Pending"   => "Chờ xác nhận",
            "Shipping"  => "Đang giao",
            "Completed" => "Hoàn thành",
            "Cancelled" => "Đã hủy",
            _           => status ?? "Không xác định"
        };
    }
}