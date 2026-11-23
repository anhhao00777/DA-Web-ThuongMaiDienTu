namespace EcoWebApp.Models.DTOs {
    public class PageControlViewModel {
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; } = 1;
        public Dictionary<string, string> Routes { get; set; } = [];
        public string Fragment { set; get; } = string.Empty;
        public string Controller { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;

    }
}
