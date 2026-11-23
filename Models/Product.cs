using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcoWebApp.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        // [Required]
        [Required(ErrorMessage = "Vui lòng chọn danh mục sách.")]
        [Range(1, int.MaxValue, ErrorMessage = "Danh mục không hợp lệ.")]
        public int CategoryId { get; set; }

        // [Required]
        // [MaxLength(255)]
        [Required(ErrorMessage = "Tên sách không được để trống.")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Tên sách phải từ 2 đến 200 ký tự.")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Tên tác giả không được để trống.")]
        [StringLength(150, ErrorMessage = "Tên tác giả tối đa 150 ký tự.")]
        public string? Author { get; set; }

        [Required(ErrorMessage = "Nhà xuất bản không được để trống.")]
        [StringLength(150, ErrorMessage = "Nhà xuất bản tối đa 150 ký tự.")]
        public string? Publisher { get; set; }

        [StringLength(2000, ErrorMessage = "Mô tả sách không được vượt quá 2000 ký tự.")]
        public string? Description { get; set; }

        // [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Required(ErrorMessage = "Giá bán không được để trống.")]
        [Range(1000, 100000000, ErrorMessage = "Giá bán phải từ 1.000đ đến 100.000.000đ.")]
        public decimal Price { get; set; }

        // [Required]
        [Required(ErrorMessage = "Số lượng tồn kho không được để trống.")]
        [Range(0, 100000, ErrorMessage = "Số lượng tồn kho phải lớn hơn hoặc bằng 0.")]
        public int Stock { get; set; }

        [Column(TypeName = "varchar(255)")]
        [Required(ErrorMessage = "Đường dẫn ảnh bìa không được để trống.")]
        [Url(ErrorMessage = "Đường dẫn ảnh (URL) không đúng định dạng.")]
        public string? ImageUrl { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsDeleted { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }

        public ICollection<CartItem>? CartItems { get; set; }
        public ICollection<OrderItem>? OrderItems { get; set; }
    }
}
