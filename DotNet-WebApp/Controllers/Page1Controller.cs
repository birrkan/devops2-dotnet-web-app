using Microsoft.AspNetCore.Mvc;
using DotNet_WebApp.Data;
using DotNet_WebApp.Models;
using System.Linq;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace DotNet_WebApp.Controllers
{
    public class Page1Controller : Controller
    {
    /*  ############################
         Dependency Injections (DI)
        ############################*/
        private readonly ApplicationDbContext _context;
        public Page1Controller(ApplicationDbContext context)
        {
            _context = context;
        }

    /*  ############################
                    CRUD
        ############################*/
        [HttpGet]
        public IActionResult Page1(){
            var notes = _context.Notes.ToList();
            ViewBag.Notes = notes;
            return View(new Note());
        }

        [HttpPost]
        public IActionResult Page1(Note note){
            if (ModelState.IsValid)
            {
                _context.Notes.Add(note);
                _context.SaveChanges();
                return RedirectToAction("Page1");
            }
            var notes = _context.Notes.ToList();
            ViewBag.Notes = notes;
            return View(note);
        }
    }
}
