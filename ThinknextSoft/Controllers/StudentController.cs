using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ThinknextSoft.Dbcontext;
using ThinknextSoft.Models;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace ThinknextSoft.Controllers
{
    public class StudentController : Controller
    {
        private readonly AppDbcontext _context;

        public StudentController(AppDbcontext context)
        {
            _context = context;
        }   // Student List Page (optional)
        public IActionResult Index()
        {
            var students = _context.Student.Include(s => s.Class).ToList();
            return View(students);
        }

        // GET: Show Add Student form
        public IActionResult Create()
        {
            ViewBag.Classes = new SelectList(_context.Class, "ClassId", "ClassName");
            ViewBag.GeneratedRollNo = ""; // Initially blank
            return View();
        }

        [HttpPost]
        public IActionResult Create(Student student)
        {
            if (student.ClassId == 0)
            {
                ModelState.AddModelError("ClassId", "Please select a class.");
            }

            if (ModelState.IsValid)
            {
                var existingStudent = _context.Student
                    .FirstOrDefault(s => s.ClassId == student.ClassId && s.RollNo == student.RollNo);

                if (existingStudent != null)
                {
                    ModelState.AddModelError("", $"Roll number {student.RollNo} already exists in this class.");
                }
                else
                {
                    var maxRollNo = _context.Student
                        .Where(s => s.ClassId == student.ClassId)
                        .Select(s => s.RollNo)
                        .OrderByDescending(r => Convert.ToInt32(r))
                        .FirstOrDefault();

                    int newRollNo = 1;
                    if (!string.IsNullOrEmpty(maxRollNo))
                    {
                        newRollNo = Convert.ToInt32(maxRollNo) + 1;
                    }

                    student.RollNo = newRollNo.ToString();

                    _context.Student.Add(student);
                    _context.SaveChanges();

                    // ViewBag me alert message set karo
                    ViewBag.AlertMessage = $"Student saved successfully. Your Roll No is {student.RollNo}.";

                    // Form ko blank karne ke liye new model return karo
                    ModelState.Clear();
                    student = new Student();
                }
            }

            foreach (var state in ModelState)
            {
                foreach (var error in state.Value.Errors)
                {
                    Console.WriteLine($"Key: {state.Key}, Error: {error.ErrorMessage}");
                }
            }

            ViewBag.Classes = new SelectList(_context.Class, "ClassId", "ClassName", student.ClassId);
            return View(student);
        }


    }
}
