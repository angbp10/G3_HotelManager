using Microsoft.AspNetCore.Mvc;

namespace G3_HotelManager.Controllers
{
    public class ClienteController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
