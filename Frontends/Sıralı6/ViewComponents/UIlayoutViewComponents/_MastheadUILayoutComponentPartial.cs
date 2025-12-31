using Microsoft.AspNetCore.Mvc;

namespace Sıralı6.ViewComponents.UIlayoutViewComponents
{
    public class _MastheadUILayoutComponentPartial :ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
