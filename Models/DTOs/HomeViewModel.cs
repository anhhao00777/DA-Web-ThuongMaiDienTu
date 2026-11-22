namespace EcoWebApp.Models.DTOs {
    public class HomeViewModel {
        public IEnumerable<Product> Products { get; set; } = [];
        public PageControlViewModel PageControl { set; get; } = new();


    }
}
