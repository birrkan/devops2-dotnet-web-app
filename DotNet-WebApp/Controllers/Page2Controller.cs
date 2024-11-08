using Microsoft.AspNetCore.Mvc;

namespace DotNet_WebApp.Controllers
{
    public class Page2Controller : Controller
    {
        public IActionResult Page2()
        {
            return View();
        }
    }
}