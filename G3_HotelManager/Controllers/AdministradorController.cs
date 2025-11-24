using Microsoft.AspNetCore.Mvc;

namespace G3_HotelManager.Controllers
{
    public class AdministradorController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
