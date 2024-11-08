using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using DotNet_WebApp.Models;
using DotNet_WebApp.Data;

namespace DotNet_WebApp.Controllers;

public class HomeController : Controller
{
/* ############################
    Dependency Injections (DI)
   ############################*/
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger){
        _logger = logger;
    }


/* ###########################
              PAGES
   ###########################*/
    public IActionResult Index(){
        return View();
    }

    public IActionResult Privacy(){
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error(){
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
