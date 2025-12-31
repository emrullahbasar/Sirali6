using Microsoft.AspNetCore.Mvc;

namespace Sıralı6.WebUI.Controllers
{
    public class SignalrBlogController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
