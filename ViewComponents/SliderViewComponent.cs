using Microsoft.AspNetCore.Mvc;
using EcoWebApp.Models;
namespace EcoWebApp.ViewComponents {
    public class SliderViewComponent : ViewComponent {
        public IViewComponentResult Invoke() {
            return View();
        }
    }
}
