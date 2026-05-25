using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ThinknextSoft.Dbcontext;
using ThinknextSoft.Models;
namespace ThinknextSoft.Controllers
{
    public class ClassController : Controller
    {
        private readonly AppDbcontext _context;

        public ClassController(AppDbcontext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var classes = _context.Class.ToList();
            return View(classes);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Classess cls)
        {
            if (ModelState.IsValid)
            {
                _context.Class.Add(cls);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            var errors = ModelState.Values.SelectMany(v => v.Errors).ToList();

            foreach (var error in errors)
            {
                System.Diagnostics.Debug.WriteLine("Validation Error: " + error.ErrorMessage);
            }

            return View(cls);
        }


    }
}
