using Microsoft.AspNetCore.Mvc;
using EcoWebApp.Models;

namespace EcoWebApp.ViewComponents {
    public class FooterViewComponent : ViewComponent {

        public IViewComponentResult Invoke() {
            return View();
        }
    }
}
