using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ThinknextSoft.Dbcontext;
using ThinknextSoft.Models;

namespace ThinknextSoft.Controllers
{
    
    public class SearchController : Controller
    {
        private readonly AppDbcontext _context;

        public SearchController(AppDbcontext context)
        {
            _context = context;
        }

        // ================= VIEW =================
        [HttpGet]
        public IActionResult Searchall()
        {
            return View();
        }

        // ================= NORMAL SEARCH =================
        [HttpPost]
        public async Task<IActionResult> Searchall(string searchColumn, string searchValue)
        {
            string role = HttpContext.Session.GetString("UserRole") ?? "";

            // EmailViewer cannot access normal search
            if (role == "EmailViewer")
            {
                return Json(new
                {
                    success = false,
                    message = "Access denied"
                });
            }

            if (string.IsNullOrEmpty(searchColumn) ||
                string.IsNullOrEmpty(searchValue))
            {
                return Json(new
                {
                    success = true,
                    data = new List<object>()
                });
            }

            // Allowed columns security
            var allowedColumns = new HashSet<string>
            {
                "Session",
                "StudentName",
                "FatherName",
                "FatherMobileNo",
                "StudentMobileNo",
                "Course",
                "Qualification",
                "CollegeName",
                "StudentCollegeName",
                "TrainingMode",
                "TrainingBatch",
                "BatchCode",
                "EmailID"
            };

            if (!allowedColumns.Contains(searchColumn))
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid column"
                });
            }

            string sql = $@"
                SELECT
                    Session,
                    IDNo,
                    StudentName,
                    FatherName,
                    StudentCollegeName,
                    Course,
                    TrainingMode,
                    BatchCode,
                    EmailID
                FROM Admissions
                WHERE {searchColumn} LIKE @searchValue";

            List<object> results = new();

            using var conn = _context.Database.GetDbConnection();

            await conn.OpenAsync();

            using var cmd = conn.CreateCommand();

            cmd.CommandText = sql;

            var param = cmd.CreateParameter();

            param.ParameterName = "@searchValue";

            param.Value = "%" + searchValue + "%";

            cmd.Parameters.Add(param);

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                results.Add(new
                {
                    session = reader["Session"]?.ToString(),
                    idNo = reader["IDNo"] != DBNull.Value
                            ? Convert.ToInt64(reader["IDNo"])
                            : 0,

                    studentName = reader["StudentName"]?.ToString(),

                    fatherName = reader["FatherName"]?.ToString(),

                    studentCollegeName = reader["StudentCollegeName"]?.ToString(),

                    course = reader["Course"]?.ToString(),

                    trainingMode = reader["TrainingMode"]?.ToString(),

                    batchCode = reader["BatchCode"]?.ToString(),

                    // IMPORTANT
                    emailId = reader["EmailID"]?.ToString()
                });
            }

            return Json(new
            {
                success = true,
                data = results
            });
        }

        // ================= EMAIL VIEWER SEARCH =================


        [HttpPost]
        public async Task<IActionResult> GetLedgerSummaryByEmail(string searchValue)
        {
            string role = HttpContext.Session.GetString("UserRole") ?? "";

            // Only EmailViewer allowed
            if (role != "EmailViewer")
            {
                return Json(new
                {
                    success = false,
                    message = "Access Denied"
                });
            }

            if (string.IsNullOrEmpty(searchValue))
            {
                return Json(new
                {
                    success = false,
                    message = "Please enter Email / Mobile / Student Name / ID No"
                });
            }

            searchValue = searchValue.Trim();

            // ================= SEARCH =================
            var student = await _context.Admissions
                .FirstOrDefaultAsync(x =>

                    // EMAIL
                    x.EmailID == searchValue ||

                    // STUDENT MOBILE
                    x.StudentMobileNo == searchValue ||

                    // FATHER MOBILE
                    x.FatherMobileNo == searchValue ||

                    // STUDENT NAME
                    x.StudentName.Contains(searchValue) ||

                    // ID NO
                    x.IDNo.ToString() == searchValue
                );

            if (student == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Student not found"
                });
            }

            long idNo = student.IDNo;

            // ================= LEDGER =================
            var ledger = _context.Ledger
                .Where(x => x.IDNo == idNo);

            decimal totalDebit =
                await ledger.SumAsync(x => (decimal?)x.Debit) ?? 0;

            decimal totalCredit =
                await ledger.SumAsync(x => (decimal?)x.Credit) ?? 0;

            decimal balance = totalDebit - totalCredit;

            // ================= RESPONSE =================
            return Json(new
            {
                success = true,

                data = new
                {
                    idNo = student.IDNo,

                    studentName = student.StudentName,

                    fatherName = student.FatherName,

                    fatherMobileNo = student.FatherMobileNo,

                    studentMobileNo = student.StudentMobileNo,

                    course = student.Course,

                    emailId = student.EmailID,

                    totalDebit = totalDebit,

                    totalCredit = totalCredit,

                    balance = balance
                }
            });
        }






        //[HttpPost]
        //public async Task<IActionResult> GetLedgerSummaryByEmail(string emailId)
        //{
        //    string role = HttpContext.Session.GetString("UserRole") ?? "";

        //    // Only EmailViewer allowed
        //    if (role != "EmailViewer")
        //    {
        //        return Json(new
        //        {
        //            success = false,
        //            message = "Access Denied"
        //        });
        //    }

        //    if (string.IsNullOrEmpty(emailId))
        //    {
        //        return Json(new
        //        {
        //            success = false,
        //            message = "Email required"
        //        });
        //    }

        //    // Find student by email
        //    var student = await _context.Admissions
        //        .FirstOrDefaultAsync(x => x.EmailID == emailId);

        //    if (student == null)
        //    {
        //        return Json(new
        //        {
        //            success = false,
        //            message = "Student not found"
        //        });
        //    }

        //    long idNo = student.IDNo;

        //    // Get ledger
        //    var ledger = _context.Ledger
        //        .Where(x => x.IDNo == idNo);

        //    decimal totalDebit =
        //        await ledger.SumAsync(x => (decimal?)x.Debit) ?? 0;

        //    decimal totalCredit =
        //        await ledger.SumAsync(x => (decimal?)x.Credit) ?? 0;

        //    decimal balance = totalDebit - totalCredit;

        //    return Json(new
        //    {
        //        success = true,

        //        data = new
        //        {
        //            idNo = student.IDNo,

        //            studentName = student.StudentName,

        //            fatherName = student.FatherName,

        //            fatherMobileNo = student.FatherMobileNo,

        //            studentMobileNo = student.StudentMobileNo,

        //            course = student.Course,

        //            emailId = student.EmailID,

        //            totalDebit = totalDebit,

        //            totalCredit = totalCredit,

        //            balance = balance
        //        }
        //    });
        //}
    }
}