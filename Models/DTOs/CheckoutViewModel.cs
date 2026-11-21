namespace EcoWebApp.Models
{
    /// <summary>
    /// ViewModel tổng hợp cho trang Checkout:
    /// - ShippingInfo: thông tin giao hàng (binding form POST)
    /// - CartItems: danh sách sản phẩm trong giỏ để hiển thị tóm tắt
    /// - SelectedIds: danh sách ID CartItem được khách tích chọn từ trang Cart
    /// </summary>
    public class CheckoutViewModel
    {
        public ShippingDto ShippingInfo { get; set; } = new ShippingDto();

        /// <summary>
        /// Danh sách sản phẩm giỏ hàng (đã Include Product) để render bảng tóm tắt
        /// </summary>
        public List<CartItem> CartItems { get; set; } = new List<CartItem>();

        /// <summary>
        /// IDs của CartItem mà khách đã tick chọn từ trang Cart (truyền qua query string hoặc hidden field)
        /// Rỗng = lấy toàn bộ giỏ hàng
        /// </summary>
        public List<int> SelectedIds { get; set; } = new List<int>();
    }
}
