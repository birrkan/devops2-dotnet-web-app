using Microsoft.AspNetCore.Mvc;

namespace DotNet_WebApp.Controllers
{
    public class Page3Controller : Controller
    {
        public IActionResult Page3()
        {
            return View();
        }
    }
}