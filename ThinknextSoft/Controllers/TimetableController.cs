using Microsoft.AspNetCore.Mvc;
using ThinknextSoft.Dbcontext;
using ThinknextSoft.Models;

namespace ThinknextSoft.Controllers
{
    public class TimetableController : Controller
    {
        private readonly AppDbcontext _context; 
        public TimetableController(AppDbcontext context)
        {
            _context = context;
          
        }
        public IActionResult Index()
        {
            var timetable = _context.Timetables.ToList();
            return View(timetable);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Timetable model)
        {
            if (ModelState.IsValid)
            {
                _context.Timetables.Add(model);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(model);
        }
    }
}
