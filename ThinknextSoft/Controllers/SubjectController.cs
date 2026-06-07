using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ThinknextSoft.Dbcontext;
using ThinknextSoft.Models;
using System.Linq;
using System;

namespace ThinknextSoft.Controllers
{
    public class SubjectController : Controller
    {
        private readonly AppDbcontext _context;

        public SubjectController(AppDbcontext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult Confirm()
        {
            return View();
        }
        public IActionResult Index()
        {
            var subjects = _context.Subjects.Include(s => s.Class).Include(s => s.Teacher).ToList();
            return View(subjects);
        }

        public IActionResult Create()
        {
            PopulateDropdowns();
            return View();
        }

        [HttpPost]
        public IActionResult Create(SubjectViewModel vm)
        {
            if (ModelState.IsValid)
            {
                var sub = new Subject
                {
                    SubjectName = vm.SubjectName,
                    ClassId = vm.ClassId,
                    TeacherId = vm.TeacherId
                };
                _context.Subjects.Add(sub);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            PopulateDropdowns(vm.ClassId, vm.TeacherId);
            return View(vm);
        }


        //[HttpPost]
        //public IActionResult Create(Subject sub)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        _context.Subjects.Add(sub);
        //        _context.SaveChanges();
        //        return RedirectToAction("Index");
        //    }

        //    // Debug: check posted values and errors
        //   Console.WriteLine($"SubjectName: {sub.SubjectName}");
        //    Console.WriteLine($"ClassId: {sub.ClassId}");
        //    Console.WriteLine($"TeacherId: {sub.TeacherId}");

        //    foreach (var state in ModelState)
        //    {
        //        foreach (var error in state.Value.Errors)
        //        {
        //            Console.WriteLine($"Key: {state.Key}, Error: {error.ErrorMessage}");
        //        }
        //    }

        //    PopulateDropdowns(sub.ClassId, sub.TeacherId);
        //    return View(sub);
        //}


        private void PopulateDropdowns(int? selectedClassId = null, int? selectedTeacherId = null)
        {
            ViewBag.Classes = new SelectList(_context.Class, "ClassId", "ClassName", selectedClassId);
            ViewBag.Teachers = new SelectList(_context.Teacher, "TeacherId", "TeacherName", selectedTeacherId);
        }
    }
}
