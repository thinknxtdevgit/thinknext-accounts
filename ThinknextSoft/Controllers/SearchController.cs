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
        public async Task<IActionResult> Searchall(
         string searchColumn,
         string searchValue,
         DateTime? startDate,
         DateTime? endDate)
        {
            string role = HttpContext.Session.GetString("UserRole") ?? "";

            if (role == "EmailViewer")
            {
                return Json(new
                {
                    success = false,
                    message = "Access denied"
                });
            }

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

            string sql = @"
        SELECT
            Session,
            IDNo,
            StudentName,
            FatherName,
            StudentCollegeName,
            Qualification,
            Course,
            TrainingMode,
            EmailID,
            TrainingBatch,
            RigistationDate
        FROM Admissions
        WHERE 1 = 1 ";

            using var conn = _context.Database.GetDbConnection();

            await conn.OpenAsync();

            using var cmd = conn.CreateCommand();

            // Search Filter
            if (!string.IsNullOrWhiteSpace(searchValue)
                && !string.IsNullOrWhiteSpace(searchColumn)
                && allowedColumns.Contains(searchColumn))
            {
                sql += $" AND {searchColumn} LIKE @searchValue";

                var searchParam = cmd.CreateParameter();
                searchParam.ParameterName = "@searchValue";
                searchParam.Value = "%" + searchValue.Trim() + "%";

                cmd.Parameters.Add(searchParam);
            }

            // Start Date Filter
            if (startDate.HasValue)
            {
                sql += " AND CAST(RigistationDate AS DATE) >= @startDate";

                var startParam = cmd.CreateParameter();
                startParam.ParameterName = "@startDate";
                startParam.Value = startDate.Value.Date;

                cmd.Parameters.Add(startParam);
            }

            // End Date Filter
            if (endDate.HasValue)
            {
                sql += " AND CAST(RigistationDate AS DATE) <= @endDate";

                var endParam = cmd.CreateParameter();
                endParam.ParameterName = "@endDate";
                endParam.Value = endDate.Value.Date;

                cmd.Parameters.Add(endParam);
            }

            sql += " ORDER BY RigistationDate DESC";

            cmd.CommandText = sql;

            List<object> results = new();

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

                    qualification = reader["Qualification"]?.ToString(),

                    course = reader["Course"]?.ToString(),

                    trainingMode = reader["TrainingMode"]?.ToString(),

                    emailId = reader["EmailID"]?.ToString(),

                    trainingBatch = reader["TrainingBatch"]?.ToString(),

                    rigistationDate = reader["RigistationDate"] != DBNull.Value
                        ? Convert.ToDateTime(reader["RigistationDate"])
                            .ToString("dd/MM/yyyy")
                        : ""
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


    }
}