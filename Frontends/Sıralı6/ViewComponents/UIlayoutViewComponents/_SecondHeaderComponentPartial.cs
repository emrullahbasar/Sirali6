using Microsoft.AspNetCore.Mvc;

namespace Sıralı6.WebUI.ViewComponents.UIlayoutViewComponents
{
    public class _SecondHeaderComponentPartial:ViewComponent
    {
     public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
