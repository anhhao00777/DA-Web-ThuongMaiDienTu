using Microsoft.AspNetCore.Mvc;
using EcoWebApp.Models;
namespace EcoWebApp.ViewComponents {
    public class FeaturedViewComponent : ViewComponent {
        public IViewComponentResult Invoke() {
            return View();
        }
    }
}
