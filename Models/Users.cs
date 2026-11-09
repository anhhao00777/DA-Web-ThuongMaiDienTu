using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcoWebApp.Models {
    public class Users {
        [Key]
        public int Id { get; set; }

        [Required]
        [Column(TypeName = "varchar(255)")]
        public string Email { get; set; } = null!;

        [Required]
        [Column(TypeName = "varchar(255)")]
        public string PasswordHash { get; set; } = null!;

        [Required]
        [MaxLength(255)]
        public string FullName { get; set; } = null!;

        [Column(TypeName = "varchar(20)")]
        public string? Phone { get; set; } // Không có NN

        public string? Address { get; set; }

        [Required]
        [Column(TypeName = "varchar(50)")]
        public string Role { get; set; } = null!;

        public bool IsActive { get; set; } = true;

        public bool IsDeleted { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties (Mối quan hệ 1-nhiều)
        public ICollection<Order>? Orders { get; set; }
        public ICollection<CartItem>? CartItems { get; set; }

    }
}
