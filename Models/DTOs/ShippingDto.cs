using System.ComponentModel.DataAnnotations;

namespace EcoWebApp.Models 
{
    public class ShippingDto
    {
        [Required(ErrorMessage = "Vui lòng nhập họ tên người nhận.")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng.")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
        [RegularExpression(@"^(0[3|5|7|8|9])+([0-9]{8})$", ErrorMessage = "Số điện thoại không hợp lệ.")]
        public string PhoneNumber { get; set; } = string.Empty;

        public string? Note { get; set; }
    }
}