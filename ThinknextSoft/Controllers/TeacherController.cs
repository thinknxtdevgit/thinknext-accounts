using Microsoft.AspNetCore.Mvc;
using ThinknextSoft.Dbcontext;
using ThinknextSoft.Models;
using System.Linq;

namespace ThinknextSoft.Controllers
{
    public class TeacherController : Controller
    {
        private readonly AppDbcontext _context;

        public TeacherController(AppDbcontext context)
        {
            _context = context;
        }

        // Teacher list page (optional)
        public IActionResult Index()
        {
            var teachers = _context.Teacher.ToList();
            return View(teachers);
        }

        // GET: Show Add Teacher form
        public IActionResult Create()
        {
            return View();
        }

        // POST: Save new teacher
        [HttpPost]
        public IActionResult Create(Teacher teacher)
        {
            if (ModelState.IsValid)
            {
                _context.Teacher.Add(teacher);
                _context.SaveChanges();
                return RedirectToAction("Index"); // after save redirect to list
            }
            Console.WriteLine($"TeacherId: {teacher.TeacherId}");
            Console.WriteLine($"TeacherName: {teacher.TeacherName}");
     
            foreach (var state in ModelState)
            {
                foreach (var error in state.Value.Errors)
                {
                    Console.WriteLine($"Key: {state.Key}, Error: {error.ErrorMessage}");
                }
            }
            return View(teacher);
        }
    }
}
