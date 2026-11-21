namespace EcoWebApp.Models.DTOs {
    public class ProductViewModel {
        public Product Product { get; set; } = new Product();
        public List<Product> SameCategory { get; set; } = [];

    }
}
