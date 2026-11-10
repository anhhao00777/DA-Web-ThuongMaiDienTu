using Microsoft.AspNetCore.Mvc;
using EcoWebApp.Models;
namespace EcoWebApp.ViewComponents {
    public class RightbarViewComponent : ViewComponent {
        public IViewComponentResult Invoke() {
            return View();
        }
    }
}
