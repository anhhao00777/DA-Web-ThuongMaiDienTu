using Microsoft.AspNetCore.Mvc;
using EcoWebApp.Data;
using EcoWebApp.Models;
namespace EcoWebApp.ViewComponents {
    public class TopbarViewComponent : ViewComponent {
        
        public IViewComponentResult Invoke() {
            //if(HttpContext.Session.Get("UserName") != null) {
            //    ViewBag.UserName = HttpContext.Session.GetString("UserName");
            //}
            return View();
        }
    }
}
