using Microsoft.AspNetCore.Mvc;
using ThinknextSoft.Dbcontext;
using Microsoft.EntityFrameworkCore;
namespace ThinknextSoft.Controllers
{
    public class UpdateEmpController : Controller
    {
        private readonly AppDbcontext _context;

        public UpdateEmpController(AppDbcontext context)
        {
            _context = context;
        }

        // ================= VIEW =================

        [HttpGet]
        public IActionResult Index()
        {
            string role = HttpContext.Session.GetString("UserRole") ?? "";

            if (role != "updateemp")
            {
                return RedirectToAction("AccessDenied", "Home");
            }

            return View();
        }

        // ================= SEARCH =================

        [HttpPost]
        public async Task<IActionResult> SearchStudent(long idNo)
        {
            string role = HttpContext.Session.GetString("UserRole") ?? "";

            if (role != "updateemp")
            {
                return Json(new
                {
                    success = false,
                    message = "Access Denied"
                });
            }

            var student = await _context.Admissions
                .FirstOrDefaultAsync(x => x.IDNo == idNo);

            if (student == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Student not found"
                });
            }

            return Json(new
            {
                success = true,

                data = new
                {
                    idNo = student.IDNo,
                    studentName = student.StudentName,
                    emailId = student.EmailID,
                    mobileNo = student.StudentMobileNo,
                    fatherName = student.FatherName,
                    course = student.Course
                }
            });
        }

        // ================= UPDATE =================

        [HttpPost]
        public async Task<IActionResult> UpdateStudent(
            long idNo,
            string studentName,
            string emailId,
            string mobileNo,
            string course)
        {
            string role = HttpContext.Session.GetString("UserRole") ?? "";

            if (role != "updateemp")
            {
                return Json(new
                {
                    success = false,
                    message = "Access Denied"
                });
            }

            var admission = await _context.Admissions
                .FirstOrDefaultAsync(x => x.IDNo == idNo);

            if (admission == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Student not found"
                });
            }

            // OLD EMAIL
            string oldEmail = admission.EmailID ?? "";

            // UPDATE ADMISSION
            admission.StudentName = studentName;
            admission.EmailID = emailId;
            admission.StudentMobileNo = mobileNo;
            admission.Course = course;

            // UPDATE LEDGER TABLE
            var ledgerRecords = await _context.Ledger
                .Where(x => x.IDNo == idNo)
                .ToListAsync();

            foreach (var item in ledgerRecords)
            {
                item.StudentName = studentName;
                item.Course = course;
            }

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = "Updated Successfully"
            });
        }
    }
}