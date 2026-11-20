using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace EcoWebApp.Models {
    public class UserInput {
        public string? Id { get; set; }

        [Required]
        [MaxLength(255)]
        [Display(Name = "Họ và Tên")]
        [StringLength(255, ErrorMessage = "Họ và Tên không được vượt quá 255 ký tự")]
        public string FullName { get; set; } = null!;
        
        [EmailAddress(ErrorMessage ="Email không đúng định dạng")]        
        public string? Email { get; set; }

        public string? Username { get; set; }
        
        [Column(TypeName = "varchar(20)")]
        [Display(Name = "Số điện thoại")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        public string? Phone { get; set; }
        
        [Display(Name = "Địa chỉ")]
        [StringLength(300, ErrorMessage = "Địa chỉ không được vượt quá 300 ký tự")]
        public string? Address { get; set; }

        //[Display(Name ="Avatar")]
        //public IFormFile? Avatar { get; set; }

    }
}
