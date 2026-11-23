using Microsoft.AspNetCore.Mvc;
using EcoWebApp.Models;
namespace EcoWebApp.ViewComponents {
    public class UrlpathViewComponent : ViewComponent {
        
        public IViewComponentResult Invoke(HttpContent context) {

            return View();
        }
    }
}
