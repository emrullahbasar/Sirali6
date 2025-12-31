using Microsoft.AspNetCore.Mvc;

namespace Sıralı6.WebUI.Controllers
{
    public class ServiceController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
