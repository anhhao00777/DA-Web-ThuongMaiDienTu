namespace EcoWebApp.Areas.Admin.Models {
    public class ProductInput {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public IFormFile Image { get; set; } = null!;
        public int CategoryId { get; set; }
        public string? Author { get; set; }
        public string? Publisher { get; set; }

    }
}
