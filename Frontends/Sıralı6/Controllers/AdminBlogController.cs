using Microsoft.AspNetCore.Mvc;

namespace Sıralı6.WebUI.Controllers
{
    public class AdminBlogController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
