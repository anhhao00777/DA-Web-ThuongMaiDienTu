using Microsoft.AspNetCore.Mvc;
using EcoWebApp.Data;
using System.Threading.Tasks;

namespace EcoWebApp.Controllers
{
    // Đổi đường dẫn truy cập thành /connectcheck
    [Route("connectcheck")]
    public class ConnectCheckController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ConnectCheckController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            bool isConnected = await _context.Database.CanConnectAsync();

            if (isConnected)
            {
                return Content("🟢 Kết nối CSDL SQL Server qua EF Core THÀNH CÔNG!");
            }

            return Content("🔴 Kết nối CSDL THẤT BẠI. Vui lòng kiểm tra lại chuỗi kết nối trong appsettings.Development.json!");
        }
    }
}
