using System.ComponentModel.DataAnnotations;

namespace EcoWebApp.Areas.Admin.Models {
    public class ProductInput {
        [Required]
        [MaxLength(255)]
        public string Name { get; set; } = null!;
        [MaxLength(1000)]
        public string Description { get; set; } = null!;
        [Required]
        public decimal Price { get; set; }
        [Required]
        public int Stock { get; set; }
        public IFormFile Image { get; set; } = null!;
        public int CategoryId { get; set; }
        [Required]
        public string Author { get; set; } = string.Empty;
        [Required]
        public string Publisher { get; set; } = string.Empty;

    }
}
