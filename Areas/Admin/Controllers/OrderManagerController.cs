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

        // GET: /Admin/Orders?status=0&sortOrder=oldest&page=1
        [HttpGet("/Admin/Orders")]
        [HttpGet("/Admin/OrderManager")]
        [HttpGet("/Admin/OrderManager/Manage")]
        public async Task<IActionResult> Manage(byte? status, string sortOrder = "oldest", int page = 1)
        {
            int pageSize = 10;

            // 1. Chuẩn hóa tham số đầu vào
            string normalizedSort = sortOrder == "newest" ? "newest" : "oldest";
            byte? normalizedStatus = (status.HasValue && _allowedTransitions.ContainsKey(status.Value)) ? status : null;
            int normalizedPage = page < 1 ? 1 : page;

            // 2. Nếu URL chứa tham số sai lệch (vd: ?sortOrder=abc, ?status=99, ?page=-1) -> Redirect để làm sạch URL trên trình duyệt
            if (sortOrder != normalizedSort || status != normalizedStatus || page != normalizedPage)
            {
                return RedirectToAction(nameof(Manage), new
                {
                    status = normalizedStatus,
                    sortOrder = normalizedSort,
                    page = normalizedPage
                });
            }

            sortOrder = normalizedSort;
            status = normalizedStatus;
            page = normalizedPage;

            var query = _context.Orders
                .Include(o => o.OrderItems!)
                    .ThenInclude(oi => oi.Product)
                .AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(o => o.Status == status.Value);
            }

            // Sắp xếp theo cũ nhất (mặc định) hoặc mới nhất
            query = sortOrder == "newest"
                ? query.OrderByDescending(o => o.CreatedAt)
                : query.OrderBy(o => o.CreatedAt);

            int totalFilteredOrders = await query.CountAsync();
            int totalPages = (int)Math.Ceiling(totalFilteredOrders / (double)pageSize);
            if (totalPages > 0 && page > totalPages)
            {
                return RedirectToAction(nameof(Manage), new
                {
                    status = normalizedStatus,
                    sortOrder = normalizedSort,
                    page = totalPages
                });
            }

            var orders = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Tổng số lượng đơn hàng theo thời gian (Hôm nay & Tháng này)
            var now = DateTime.UtcNow;
            var startOfToday = now.Date;
            var startOfMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);

            ViewBag.TodayOrdersCount = await _context.Orders.CountAsync(o => o.CreatedAt >= startOfToday);
            ViewBag.MonthOrdersCount = await _context.Orders.CountAsync(o => o.CreatedAt >= startOfMonth);
            ViewBag.AllOrdersCount = await _context.Orders.CountAsync();
            ViewBag.TotalFilteredOrders = totalFilteredOrders;

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.CurrentStatus = status;
            ViewBag.CurrentSortOrder = sortOrder;
            ViewBag.AllowedTransitions = _allowedTransitions;

            return View("~/Areas/Admin/Views/OrderManager/Manage.cshtml", orders);
        }

        // POST: /Admin/Order/UpdateStatus hoặc /Admin/OrderManager/UpdateStatus
        [HttpPost("/Admin/Order/UpdateStatus")]
        [HttpPost("/Admin/OrderManager/UpdateStatus")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, byte newStatus, byte? returnStatus, string sortOrder = "oldest", int page = 1)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems!)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                TempData["Error"] = $"Không tìm thấy đơn hàng #{id}.";
                return RedirectToAction(nameof(Manage), new { status = returnStatus, sortOrder, page });
            }

            if (!CanTransition(order.Status, newStatus))
            {
                TempData["Error"] = $"Thao tác bị từ chối: Không thể chuyển đơn #{order.Id} từ \"{GetStatusText(order.Status)}\" sang \"{GetStatusText(newStatus)}\".";
                return RedirectToAction(nameof(Manage), new { status = returnStatus, sortOrder, page });
            }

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
            return RedirectToAction(nameof(Manage), new { status = returnStatus, sortOrder, page });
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