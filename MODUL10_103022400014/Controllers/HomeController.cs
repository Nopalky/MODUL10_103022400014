using Microsoft.AspNetCore.Mvc;

namespace MODUL10_103022400014.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
