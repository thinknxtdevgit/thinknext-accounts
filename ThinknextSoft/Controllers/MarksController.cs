using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ThinknextSoft.Dbcontext;
using ThinknextSoft.Models;
using System;

namespace ThinknextSoft.Controllers
{
    public class MarksController : Controller
    {
        private readonly AppDbcontext _context;

        public MarksController(AppDbcontext context)
        {
            _context = context;
        }

    
        public IActionResult Create()
        {
            ViewBag.Classes = _context.Class.ToList(); 
            return View();
        }

        // POST: Save Marks
        [HttpPost]
        public IActionResult Create(Mark mark)
        {
            if (ModelState.IsValid)
            {
                _context.Marks.Add(mark);
                _context.SaveChanges();
                return RedirectToAction("Create");
            }

            ViewBag.Classes = _context.Class.ToList(); 
            return View(mark);
        }

        public JsonResult GetStudentsByClass(int id)
        {
            var students = _context.Student
                .Where(s => s.ClassId == id)
                .Select(s => new
                {
                    studentId = s.StudentId,
                    studentName = s.StudentName
                }).ToList();

            return Json(students);
        }

        
        public JsonResult GetSubjectsByClass(int id)
        {
            var subjects = _context.Subjects
                .Where(s => s.ClassId == id)
                .Select(s => new
                {
                    subjectId = s.SubjectId,
                    subjectName = s.SubjectName
                }).ToList();

            return Json(subjects);
        }

        public IActionResult Result()
        {
            return View();
        }

        public IActionResult Search()
        {
            ViewBag.Classes = _context.Class.ToList();
            return View();
        }



        // POST: Search action
        [HttpPost]
        public IActionResult Search(int classId, string rollNo)
        {
            if (classId == 0 || string.IsNullOrEmpty(rollNo))
            {
                ViewBag.Message = "Please select Class and enter Roll No.";
                ViewBag.Classes = _context.Class.ToList();
                return View();
            }

            var student = _context.Student
                            .FirstOrDefault(s => s.ClassId == classId && s.RollNo == rollNo);

            if (student == null)
            {
                ViewBag.Message = "Student not found in selected Class with given Roll No.";
                ViewBag.Classes = _context.Class.ToList();
                return View();
            }

            var subjects = _context.Subjects
                            .Where(s => s.ClassId == student.ClassId)
                            .ToList();

            var subjectMarksList = subjects.Select(sub =>
            {
                var mark = _context.Marks
                    .FirstOrDefault(m => m.StudentId == student.StudentId && m.SubjectId == sub.SubjectId);
                return new SubjectMarks
                {
                    SubjectName = sub.SubjectName,
                    MarksObtained = mark?.MarksObtained
                };
            }).ToList();

            var model = new StudentMarksViewModel
            {
                StudentName = student.StudentName,
                RollNo = student.RollNo,
                SubjectMarksList = subjectMarksList
            };

            return View("Result", model);
        }
       
        public JsonResult GetRollNosByClass(int id)
        {
            var students = _context.Student
                                   .Where(s => s.ClassId == id)
                                   .Select(s => new
                                   {
                                       rollNo = s.RollNo,
                                       studentName = s.StudentName
                                   })
                                   .ToList();
            return Json(students);
        }

    }
}
