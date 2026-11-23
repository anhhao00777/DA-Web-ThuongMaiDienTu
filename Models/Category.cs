using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EcoWebApp.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        // [Required]
        // [MaxLength(255)]
        [Required(ErrorMessage = "Tên danh mục không được để trống.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên danh mục phải từ 2 đến 100 ký tự.")]
        public string Name { get; set; } = null!;

        [StringLength(500, ErrorMessage = "Mô tả danh mục không được vượt quá 500 ký tự.")]
        public string? Description { get; set; }

        public bool IsDeleted { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public ICollection<Product>? Products { get; set; }
    }
}
