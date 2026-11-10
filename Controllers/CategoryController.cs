using Microsoft.AspNetCore.Mvc;

namespace EcoWebApp.Controllers {
    public class CategoryController : Controller {
        public IActionResult Index() {
            return View();
        }
    }
}
