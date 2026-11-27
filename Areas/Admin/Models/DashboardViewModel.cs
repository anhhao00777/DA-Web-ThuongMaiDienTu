namespace EcoWebApp.Areas.Admin.Models
{
    public class DashboardViewModel
    {
        // Bộ lọc thời gian

        public string FilterType { get; set; } = "30days"; // today | 7days | 30days | custom
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        // Số liệu tổng quan
        public decimal TotalRevenue { get; set; }      // Tính trên đơn hàng hoàn thành
        public int TotalOrders { get; set; }
        public int CompletedOrders { get; set; }
        public int CancelledOrders { get; set; }
        public int TotalCustomers { get; set; }
        public int TotalProducts { get; set; }
        public int TotalCategories { get; set; }

        // Dữ liệu biểu đồ vòng tròn trạng thái đơn hàng
        public int PendingCount { get; set; }          // Chờ xác nhận
        public int ProcessingCount { get; set; }       // Đang giao dịch (processing + shipping)
        public int CompletedCount { get; set; }        // Hoàn thành
        public int CancelledCount { get; set; }        // Đã hủy bỏ

        // Dữ liệu biểu đồ doanh thu theo ngày
        public List<string> RevenueDates { get; set; } = new();
        public List<decimal> RevenueValues { get; set; } = new();

        // Top sản phẩm bán chạy (tính từ đơn hoàn thành)
        public List<TopSellingProductViewModel> TopProducts { get; set; } = new();
    }

    public class TopSellingProductViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public int TotalQuantity { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}