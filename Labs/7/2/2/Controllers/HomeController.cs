using Microsoft.AspNetCore.Mvc;

namespace _2.Controllers;

public class HomeController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}