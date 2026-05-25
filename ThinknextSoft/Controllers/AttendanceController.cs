using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ThinknextSoft.Dbcontext;
using ThinknextSoft.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using ThinknextSoft.Services;

namespace ThinknextSoft.Controllers
{
    public class AttendanceController : Controller
    {
        private readonly AppDbcontext _context;
        private readonly EmailService _emailService;
        public AttendanceController(AppDbcontext context, EmailService emailService) //  Add emailService here
        {
            _context = context;
            _emailService = emailService; //  Assign here
        }

        // GET: Show attendance form with students of selected class
        public IActionResult Create(int? classId)
        {
            ViewBag.Classes = new SelectList(_context.Class, "ClassId", "ClassName");
            ViewBag.SelectedClassId = classId;

            List<Student> students = new List<Student>();
            if (classId != null)
            {
                students = _context.Student
                    .Where(s => s.ClassId == classId)
                    .ToList();
            }

            return View(students);
        }

        // POST: Save attendance for multiple students
        //[HttpPost]
        //public IActionResult Create(DateTime Date, List<Attendance> Attendances)
        //{
        //    foreach (var attendance in Attendances)
        //    {
        //        // check duplicate
        //        var existing = _context.Attendance
        //            .FirstOrDefault(a => a.StudentId == attendance.StudentId && a.Date.Date == Date.Date);

        //        if (existing == null)
        //        {
        //            attendance.Date = Date.Date;
        //            _context.Attendance.Add(attendance);
        //        }
        //    }
        //    _context.SaveChanges();
        //    return RedirectToAction("Index");
        //}
        [HttpPost]
        public async Task<IActionResult> Create(DateTime Date, List<Attendance> Attendances)
        {
            foreach (var attendance in Attendances)
            {
                var existing = _context.Attendance
                    .FirstOrDefault(a => a.StudentId == attendance.StudentId && a.Date.Date == Date.Date);

                if (existing == null)
                {
                    attendance.Date = Date.Date;
                    _context.Attendance.Add(attendance);

                    //  Check if student is absent
                    if (!attendance.IsPresent)
                    {
                        //  Fetch student email
                        var student = _context.Student.FirstOrDefault(s => s.StudentId == attendance.StudentId);

                        if (student != null && !string.IsNullOrEmpty(student.Email))
                        {
                            string subject = "Absence Notification - Live Demo School";
                            string body = $@"
                        <h3>Dear Parent,</h3>
                        <p>This is to inform you that your child <b>{student.StudentName}</b> was 
                        <span style='color:red;'><b>ABSENT</b></span> on <b>{Date.ToString("dd MMM yyyy")}</b>.</p>
                        <p>Kindly ensure regular attendance for better academic performance.</p>
                        <br/>
                        <p>Regards,<br/><b>THK School</b></p>";

                            //  Send email
                            await _emailService.SendEmailAsync(student.Email, subject, body);
                        }
                    }
                }
            }

            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // Attendance List page
        public IActionResult Index(int? classId, DateTime? date)
        {
            ViewBag.Classes = new SelectList(_context.Class, "ClassId", "ClassName");
            ViewBag.SelectedClassId = classId;

            // Set default date to today if not provided
            if (date == null)
            {
                date = DateTime.Today;
            }
            ViewBag.SelectedDate = date.Value.ToString("yyyy-MM-dd");

            var attendanceList = _context.Attendance
                .Include(a => a.Student)
                .ThenInclude(s => s.Class)
                .AsQueryable();

            if (classId != null)
            {
                attendanceList = attendanceList.Where(a => a.Student.ClassId == classId);
            }

            if (date != null)
            {
                attendanceList = attendanceList.Where(a => a.Date.Date == date.Value.Date);
            }

            return View(attendanceList.OrderByDescending(a => a.Date).ToList());
        }

    }
}
