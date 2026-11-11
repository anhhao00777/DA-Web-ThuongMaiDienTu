using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EcoWebApp.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        [MaxLength(255)]
        public string CustomerName { get; set; } = null!;

        [Required]
        [Column(TypeName = "varchar(20)")]
        public string Phone { get; set; } = null!;

        [Required]
        public string Address { get; set; } = null!;

        public string? Note { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Required]
        [Column(TypeName = "varchar(50)")]
        public string Status { get; set; } = null!; // VD: Chờ xác nhận, Đã giao...

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("UserId")]
        public User? Users { get; set; }

        public ICollection<OrderItem>? OrderItems { get; set; }
    }
}
