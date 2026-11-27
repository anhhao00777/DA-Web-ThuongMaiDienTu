using System.Globalization;
using System.Text;
using EcoWebApp.Areas.Admin.Models;
using EcoWebApp.Data;
using EcoWebApp.Models;
using Microsoft.AspNetCore.Authorization;// Thư viện hỗ trợ phân quyền [Authorize]
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;// Thư viện cốt lõi cho Controller, IActionResult, View...
using Microsoft.EntityFrameworkCore;// Thư viện hỗ trợ truy vấn CSDL bất đồng bộ (ToListAsync, FirstOrDefaultAsync...)

namespace EcoWebApp.Areas.Admin.Controllers
{
    [Area("Admin")]//thuộc khu Admin
    [Authorize(Roles = "Admin")]//chỉ cho admin vào
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;

        // Constructor: Nhận ApplicationDbContext và UserManager thông qua cơ chế DI
        public DashboardController(ApplicationDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Admin/Dashboard:Nhận bộ lọc thời gian từ query string, mặc định là 30 ngày gần nhất
        public async Task<IActionResult> Index(string filterType = "30days", DateTime? fromDate = null, DateTime? toDate = null)
        {
            // Gọi hàm dùng chung để tính toán toàn bộ số liệu thống kê theo khoảng thời gian được chọn
            var model = await BuildDashboardDataAsync(filterType, fromDate, toDate);
            return View(model);
        }

        // GET: Admin/Dashboard/ExportReport
        public async Task<IActionResult> ExportReport(string filterType = "30days", DateTime? fromDate = null, DateTime? toDate = null)
        {
            // Lấy lại đúng bộ số liệu đang lọc trên màn hình
            var model = await BuildDashboardDataAsync(filterType, fromDate, toDate);
            // Lấy bộ định dạng chuẩn Việt Nam
            var viCulture = CultureInfo.GetCultureInfo("vi-VN");

            var sb = new StringBuilder();// Khởi tạo StringBuilder để xây dựng nội dung file CSV theo từng dòng
            sb.AppendLine("BAO CAO THONG KE CUA HANG - ECOWEBAPP");
            sb.AppendLine($"Khoang thoi gian,{model.FromDate:dd/MM/yyyy} - {model.ToDate:dd/MM/yyyy}");
            sb.AppendLine();// Thêm dòng trống ngăn cách các phần

            //Ghi các chỉ số tổng quan
            sb.AppendLine("1. SO LIEU TONG QUAN");
            sb.AppendLine("Chi tieu,Gia tri");
            sb.AppendLine($"Tong doanh thu (Don hoan thanh),\"{model.TotalRevenue.ToString("N0", viCulture)} VND\"");
            sb.AppendLine($"Tong so don hang,{model.TotalOrders}");
            sb.AppendLine($"Don hang thanh cong,{model.CompletedOrders}");
            sb.AppendLine($"Don hang bi huy,{model.CancelledOrders}");
            sb.AppendLine($"Tong so khach hang,{model.TotalCustomers}");
            sb.AppendLine($"Tong so san pham,{model.TotalProducts}");
            sb.AppendLine();

            sb.AppendLine("2. TY LE TRANG THAI DON HANG");
            sb.AppendLine("Trang thai,So luong don");
            sb.AppendLine($"Cho xac nhan,{model.PendingCount}");
            sb.AppendLine($"Dang giao dich,{model.ProcessingCount}");
            sb.AppendLine($"Hoan thanh,{model.CompletedCount}");
            sb.AppendLine($"Da huy bo,{model.CancelledCount}");
            sb.AppendLine();

            //Lặp qua mảng ngày và mảng doanh thu tương ứng để xuất bảng doanh thu từng ngày
            sb.AppendLine("3. DOANH THU THEO NGAY");
            sb.AppendLine("Ngay,Doanh thu (VND)");
            for (int i = 0; i < model.RevenueDates.Count; i++)
            {
                sb.AppendLine($"{model.RevenueDates[i]},{model.RevenueValues[i]}");
            }
            sb.AppendLine();

            // Phần 4: Xuất danh sách Top sản phẩm bán chạy
            sb.AppendLine("4. TOP SAN PHAM BAN CHAY");
            sb.AppendLine("Ma SP,Ten san pham,So luong da ban,Doanh thu (VND)");
            foreach (var item in model.TopProducts)
            {
                // Thoát ký tự ngoặc kép (") thành ("") nếu tên sách có chứa dấu ngoặc kép để tránh vỡ cấu trúc CSV
                var safeName = item.ProductName.Replace("\"", "\"\"");
                sb.AppendLine($"{item.ProductId},\"{safeName}\",{item.TotalQuantity},{item.TotalRevenue}");
            }

            // Thêm UTF-8 BOM để mở bằng Microsoft Excel không bị lỗi tiếng Việt
            var fileBytes = Encoding.UTF8.GetPreamble()
                .Concat(Encoding.UTF8.GetBytes(sb.ToString()))
                .ToArray();

            // Đặt tên tệp tự động theo khoảng ngày lọc
            string fileName = $"BaoCaoThongKe_{model.FromDate:yyyyMMdd}_{model.ToDate:yyyyMMdd}.csv";
            return File(fileBytes, "text/csv; charset=utf-8", fileName);
        }

        private async Task<DashboardViewModel> BuildDashboardDataAsync(
            string filterType,
            DateTime? fromDate,
            DateTime? toDate)
        {
            var today = DateTime.Today;// Lấy mốc 00:00:00 của ngày hôm nay
            DateTime start;
            DateTime end = today;

            //xác định ngày start và end theo loại bộ lọc
            switch (filterType)
            {
                case "today":
                    start = today;//chỉ lấy hôm nay
                    end = today;
                    break;
                case "7days":
                    start = today.AddDays(-6);//lùi lại 6 ngày trước= trọn 7 ngày
                    break;
                case "custom":
                    start = fromDate?.Date ?? today.AddDays(-29);//mặc định lùi 29 day
                    end = toDate?.Date ?? today;//toDate: lấy ts hôm nay
                    if (start > end) (start, end) = (end, start);//Hoán đổi nếu người dùng chọn ngày bắt đầu lớn hơn ngày kết thúc
                    break;
                case "30days":
                default:
                    filterType = "30days";
                    start = today.AddDays(-29);//mặc định 30 ngày gần nhất
                    break;
            }

        // GET: Admin/Dashboard:Nhận bộ lọc thời gian từ query string, mặc định là 30 ngày gần nhất
        public async Task<IActionResult> Index(string filterType = "30days", DateTime? fromDate = null, DateTime? toDate = null)
        {
            // Gọi hàm dùng chung để tính toán toàn bộ số liệu thống kê theo khoảng thời gian được chọn
            var model = await BuildDashboardDataAsync(filterType, fromDate, toDate);
            return View(model);
        }

        // GET: Admin/Dashboard/ExportReport
        public async Task<IActionResult> ExportReport(string filterType = "30days", DateTime? fromDate = null, DateTime? toDate = null)
        {
            // Lấy lại đúng bộ số liệu đang lọc trên màn hình
            var model = await BuildDashboardDataAsync(filterType, fromDate, toDate);
            // Lấy bộ định dạng chuẩn Việt Nam
            var viCulture = CultureInfo.GetCultureInfo("vi-VN");

            var sb = new StringBuilder();// Khởi tạo StringBuilder để xây dựng nội dung file CSV theo từng dòng
            sb.AppendLine("BAO CAO THONG KE CUA HANG - ECOWEBAPP");
            sb.AppendLine($"Khoang thoi gian,{model.FromDate:dd/MM/yyyy} - {model.ToDate:dd/MM/yyyy}");
            sb.AppendLine();// Thêm dòng trống ngăn cách các phần

            //Ghi các chỉ số tổng quan
            sb.AppendLine("1. SO LIEU TONG QUAN");
            sb.AppendLine("Chi tieu,Gia tri");
            sb.AppendLine($"Tong doanh thu (Don hoan thanh),\"{model.TotalRevenue.ToString("N0", viCulture)} VND\"");
            sb.AppendLine($"Tong so don hang,{model.TotalOrders}");
            sb.AppendLine($"Don hang thanh cong,{model.CompletedOrders}");
            sb.AppendLine($"Don hang bi huy,{model.CancelledOrders}");
            sb.AppendLine($"Tong so khach hang,{model.TotalCustomers}");
            sb.AppendLine($"Tong so san pham,{model.TotalProducts}");
            sb.AppendLine();

            sb.AppendLine("2. TY LE TRANG THAI DON HANG");
            sb.AppendLine("Trang thai,So luong don");
            sb.AppendLine($"Cho xac nhan,{model.PendingCount}");
            sb.AppendLine($"Dang giao dich,{model.ProcessingCount}");
            sb.AppendLine($"Hoan thanh,{model.CompletedCount}");
            sb.AppendLine($"Da huy bo,{model.CancelledCount}");
            sb.AppendLine();

            //Lặp qua mảng ngày và mảng doanh thu tương ứng để xuất bảng doanh thu từng ngày
            sb.AppendLine("3. DOANH THU THEO NGAY");
            sb.AppendLine("Ngay,Doanh thu (VND)");
            for (int i = 0; i < model.RevenueDates.Count; i++)
            {
                sb.AppendLine($"{model.RevenueDates[i]},{model.RevenueValues[i]}");
            }
            sb.AppendLine();

            // Phần 4: Xuất danh sách Top sản phẩm bán chạy
            sb.AppendLine("4. TOP SAN PHAM BAN CHAY");
            sb.AppendLine("Ma SP,Ten san pham,So luong da ban,Doanh thu (VND)");
            foreach (var item in model.TopProducts)
            {
                // Thoát ký tự ngoặc kép (") thành ("") nếu tên sách có chứa dấu ngoặc kép để tránh vỡ cấu trúc CSV
                var safeName = item.ProductName.Replace("\"", "\"\"");
                sb.AppendLine($"{item.ProductId},\"{safeName}\",{item.TotalQuantity},{item.TotalRevenue}");
            }

            // Thêm UTF-8 BOM để mở bằng Microsoft Excel không bị lỗi tiếng Việt
            var fileBytes = Encoding.UTF8.GetPreamble()
                .Concat(Encoding.UTF8.GetBytes(sb.ToString()))
                .ToArray();

            // Đặt tên tệp tự động theo khoảng ngày lọc
            string fileName = $"BaoCaoThongKe_{model.FromDate:yyyyMMdd}_{model.ToDate:yyyyMMdd}.csv";
            return File(fileBytes, "text/csv; charset=utf-8", fileName);
        }

        private async Task<DashboardViewModel> BuildDashboardDataAsync(
            string filterType,
            DateTime? fromDate,
            DateTime? toDate)
        {
            var today = DateTime.Today;// Lấy mốc 00:00:00 của ngày hôm nay
            DateTime start;
            DateTime end = today;

            //xác định ngày start và end theo loại bộ lọc
            switch (filterType)
            {
                case "today":
                    start = today;//chỉ lấy hôm nay
                    end = today;
                    break;
                case "7days":
                    start = today.AddDays(-6);//lùi lại 6 ngày trước= trọn 7 ngày
                    break;
                case "custom":
                    start = fromDate?.Date ?? today.AddDays(-29);//mặc định lùi 29 day
                    end = toDate?.Date ?? today;//toDate: lấy ts hôm nay
                    if (start > end) (start, end) = (end, start);//Hoán đổi nếu người dùng chọn ngày bắt đầu lớn hơn ngày kết thúc
                    break;
                case "30days":
                default:
                    filterType = "30days";
                    start = today.AddDays(-29);//mặc định 30 ngày gần nhất
                    break;
            }

            var endOfDay = end.AddDays(1).AddTicks(-1);//chuyển mốc 0h để tránh bỏ sót đơn

            //lấy từ start đến endOfDay
            var ordersInRange = await _context.Orders
                .Where(o => o.CreatedAt >= start && o.CreatedAt <= endOfDay)
                .ToListAsync();

            // Lọc danh sách đơn đã hoàn thành
            var completedOrders = ordersInRange
                .Where(e => string.Equals(e.Status, (byte)OrderStatus.Completed))
                .ToList();

            //lọc ds đơn bị hủy
            var cancelledOrders = ordersInRange
                .Where(e => string.Equals(e.Status, (byte)OrderStatus.Cancelled))
                .ToList();

            //ds đơn chờ xác nhận
            var pendingOrders = ordersInRange
                .Where(e => string.Equals(e.Status, (byte)OrderStatus.Pending))
                .ToList();
            
            //ds đơn đang giao
            var processingOrders = ordersInRange
                .Where(e =>
                    string.Equals(e.Status, (byte)OrderStatus.Shipping))
                .ToList();

            // Thống kê tổng số khách hàng, sản phẩm, danh mục
            var customerUsers = await _userManager.GetUsersInRoleAsync("User");
            var totalCustomers = customerUsers.Count(u => !u.IsDeleted);
            var totalProducts = await _context.Products.CountAsync();
            var totalCategories = await _context.Categories.CountAsync();

            // Dữ liệu biểu đồ doanh thu theo từng ngày
            var dailyRevenueDict = completedOrders
                .GroupBy(o => o.CreatedAt.Date)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.TotalAmount));

            var dates = new List<string>();
            var values = new List<decimal>();
            // Chạy vòng lặp từng ngày từ start đến end để lấp đầy biểu đồ(o đơn =0)
            for (var day = start; day <= end; day = day.AddDays(1))
            {
                dates.Add(day.ToString("dd/MM"));
                values.Add(dailyRevenueDict.TryGetValue(day, out var amount) ? amount : 0m);
            }

            // Top 5 sản phẩm bán chạy (tính trên các đơn hàng hoàn thành)
            var completedOrderIds = completedOrders.Select(o => o.Id).ToList();
            var completedOrderItems = await _context.OrderItems
                .IgnoreQueryFilters()
                .Include(oi => oi.Product)
                .Where(oi => completedOrderIds.Contains(oi.OrderId))
                .ToListAsync();

            //gom nhóm theo từng sp, sl, tổng doanh thu
            var topProducts = completedOrderItems
                .GroupBy(oi => new
                {
                    oi.ProductId,
                    Name = oi.Product != null ? oi.Product.Name : $"Sản phẩm #{oi.ProductId}",
                    ImageUrl = oi.Product != null ? oi.Product.ImageUrl : null
                })
                .Select(g => new TopSellingProductViewModel
                {
                    ProductId = g.Key.ProductId,
                    ProductName = g.Key.Name,
                    ImageUrl = g.Key.ImageUrl,
                    TotalQuantity = g.Sum(x => x.Quantity),
                    TotalRevenue = g.Sum(x => x.Quantity * x.Price)
                })
                .OrderByDescending(x => x.TotalQuantity)//ưu tiên sấp theo sl giảm dần
                .ThenByDescending(x => x.TotalRevenue)//chỉ lấy 5 đơn đầu tiên
                .Take(5)
                .ToList();

            return new DashboardViewModel
            {
                FilterType = filterType,
                FromDate = start,
                ToDate = end,

                TotalRevenue = completedOrders.Sum(x => x.TotalAmount),
                TotalOrders = ordersInRange.Count,
                CompletedOrders = completedOrders.Count,
                CancelledOrders = cancelledOrders.Count,
                TotalCustomers = totalCustomers,
                TotalProducts = totalProducts,
                TotalCategories = totalCategories,

                PendingCount = pendingOrders.Count,
                ProcessingCount = processingOrders.Count,
                CompletedCount = completedOrders.Count,
                CancelledCount = cancelledOrders.Count,

                RevenueDates = dates,
                RevenueValues = values,
                TopProducts = topProducts
            };
        }
    }
}