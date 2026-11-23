namespace EcoWebApp.Models.DTOs {
    public class CategoriesViewModel {
        public IEnumerable<Product> Products { get; set; } = [];
        public string CategoryName { get; set; } = string.Empty;
        public PageControlViewModel PageControl { set; get; } = new();


    }
}
