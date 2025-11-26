using Microsoft.AspNetCore.Mvc;

namespace ControlViajesTaxi.Web.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
