using Microsoft.AspNetCore.Mvc;

namespace _4.Components;

public class CartViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}