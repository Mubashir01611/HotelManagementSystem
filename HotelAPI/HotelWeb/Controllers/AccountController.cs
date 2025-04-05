using Microsoft.AspNetCore.Mvc;

namespace HotelWeb.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
