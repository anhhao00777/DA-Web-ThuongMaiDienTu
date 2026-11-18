using Microsoft.AspNetCore.Mvc.Rendering;
namespace EcoWebApp.Models {
    public class ProductSearchViewModel {
        public ProductSearchInput SearchInput { get; set; } = new ProductSearchInput();
        public List<Product> Results { get; set; } = new List<Product>();
        public SelectList Categories { get; set; }
        public int TotalPages { get; set; }
    }
}
