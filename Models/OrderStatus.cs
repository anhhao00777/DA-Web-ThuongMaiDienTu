namespace EcoWebApp.Models
{
    public enum OrderStatus : byte
    {
        Pending = 0,    // Chờ xác nhận
        Shipping = 1,   // Đang giao
        Completed = 2,  // Hoàn thành
        Cancelled = 3   // Đã hủy
    }
}