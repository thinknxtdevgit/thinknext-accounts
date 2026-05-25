using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ThinknextSoft.Dbcontext;
using ThinknextSoft.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text;
using System.IO;

using iTextSharp.text.pdf;
using iTextSharp.text;
using Microsoft.AspNetCore.Authorization;

namespace ThinknextSoft.Controllers
{
    [Authorize]
    public class PendingFeeController : Controller
    {
        private readonly AppDbcontext _context;

        public PendingFeeController(AppDbcontext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult PendingFee()
        {
            LoadDropdowns();
            return View(new PendingFeeViewModel());
        }

        private void LoadDropdowns()
        {
            var companyList = _context.Admissions
                .Select(c => c.CollegeName)
                .Distinct()
                .OrderBy(name => name)
                .Select(name => new SelectListItem { Value = name, Text = name })
                .ToList();

            companyList.Insert(0, new SelectListItem { Value = "", Text = "-- Select College --" });

            ViewBag.Companies = companyList;

            ViewBag.Session = _context.MasterSession
                  .Select(c => c.Session)
                  .Distinct()
                  .OrderBy(s => s)
                  .Select(session => new SelectListItem { Value = session, Text = session })
                  .ToList();

            ViewBag.Courses = _context.MasterCourses
                .Select(c => c.Course)
                .Distinct()
                .OrderBy(c => c)
                .Select(course => new SelectListItem { Value = course, Text = course })
                .ToList();
        }

        [HttpPost]
        public async Task<IActionResult> PendingFee(PendingFeeViewModel model)
        {
            var sqlBuilder = new StringBuilder(@"
                SELECT 
                    Admissions.Session,
                    Ledger.CollegeName,
                    Admissions.IDNo,
                    Admissions.StudentName,
                    Admissions.FatherName,
                    Admissions.Course,
                    Admissions.StudentMobileNo,
                    Admissions.FatherMobileNo,
                    Admissions.StudentStatus,
                    (SELECT ISNULL(SUM(Debit),0) FROM Ledger WHERE IDNo = Admissions.IDNo AND Debit > 0) AS Debit,
                    (SELECT ISNULL(SUM(Credit),0) FROM Ledger WHERE IDNo = Admissions.IDNo AND Credit > 0) AS Credit
                FROM Admissions
                INNER JOIN Ledger ON
                    Admissions.IDNo = Ledger.IDNo AND
                    Admissions.CollegeName = Ledger.CollegeName AND
                    Admissions.StudentName = Ledger.StudentName AND
                    Admissions.FatherName = Ledger.FatherName AND
                    Admissions.Course = Ledger.Course AND
                    Admissions.Session = Ledger.Session
                WHERE 1=1
            ");

            var parameters = new List<SqlParameter>();

            if (model.StartDate.HasValue && model.EndDate.HasValue)
            {
                sqlBuilder.Append(" AND Ledger.DateEntry BETWEEN @StartDate AND @EndDate");
                parameters.Add(new SqlParameter("@StartDate", model.StartDate.Value));
                parameters.Add(new SqlParameter("@EndDate", model.EndDate.Value));
            }

            if (!string.IsNullOrEmpty(model.CollegeName))
            {
                sqlBuilder.Append(" AND Admissions.CollegeName = @CollegeName");
                parameters.Add(new SqlParameter("@CollegeName", model.CollegeName));
            }

            if (!string.IsNullOrEmpty(model.Session))
            {
                sqlBuilder.Append(" AND Admissions.Session = @Session");
                parameters.Add(new SqlParameter("@Session", model.Session));
            }

            if (!string.IsNullOrEmpty(model.Courses))
            {
                sqlBuilder.Append(" AND Admissions.Course = @Courses");
                parameters.Add(new SqlParameter("@Courses", model.Courses));
            }

            sqlBuilder.Append(@"
                GROUP BY 
                    Admissions.Session,
                    Ledger.CollegeName,
                    Admissions.IDNo,
                    Admissions.StudentName,
                    Admissions.FatherName,
                    Admissions.Course,
                    Admissions.StudentMobileNo,
                    Admissions.FatherMobileNo,
                    Admissions.StudentStatus
            ");

            var results = await _context.Pendingresult
                .FromSqlRaw(sqlBuilder.ToString(), parameters.ToArray())
                .ToListAsync();

            model.Results = results;

            ViewBag.TotalCredits = results.Sum(x => x.Credit ?? 0);
            ViewBag.TotalDebits = results.Sum(x => x.Debit ?? 0);
            ViewBag.Balance = results.Sum(x => (x.Debit ?? 0) - (x.Credit ?? 0));
            ViewBag.TotalRecords = results.Count;

            LoadDropdowns();
            return View(model);
        }


        [HttpGet]
        public async Task<IActionResult> PendingFeeGeneratePdf(string? CollegeName, string? Session, string? Courses, bool? UseDateFilter, string? StartDate, string? EndDate)
        {
            DateTime start = DateTime.MinValue;
            DateTime end = DateTime.MaxValue;

            if (UseDateFilter == true && DateTime.TryParse(StartDate, out var s) && DateTime.TryParse(EndDate, out var e))
            {
                start = s;
                end = e;
            }

            var sqlBuilder = new StringBuilder(@"
                SELECT 
                    Admissions.Session,
                    Ledger.CollegeName,
                    Admissions.IDNo,
                    Admissions.StudentName,
                    Admissions.FatherName,
                    Admissions.Course,
                    Admissions.StudentMobileNo,
                    Admissions.FatherMobileNo,
                    Admissions.StudentStatus,
                    (SELECT ISNULL(SUM(Debit),0) FROM Ledger WHERE IDNo = Admissions.IDNo AND Debit > 0) AS Debit,
                    (SELECT ISNULL(SUM(Credit),0) FROM Ledger WHERE IDNo = Admissions.IDNo AND Credit > 0) AS Credit
                FROM Admissions
                INNER JOIN Ledger ON
                    Admissions.IDNo = Ledger.IDNo AND
                    Admissions.CollegeName = Ledger.CollegeName AND
                    Admissions.StudentName = Ledger.StudentName AND
                    Admissions.FatherName = Ledger.FatherName AND
                    Admissions.Course = Ledger.Course AND
                    Admissions.Session = Ledger.Session
                WHERE 1=1
            ");

            var parameters = new List<SqlParameter>();

            if (UseDateFilter == true)
            {
                sqlBuilder.Append(" AND Ledger.DateEntry BETWEEN @StartDate AND @EndDate");
                parameters.Add(new SqlParameter("@StartDate", start));
                parameters.Add(new SqlParameter("@EndDate", end));
            }

            if (!string.IsNullOrEmpty(CollegeName))
            {
                sqlBuilder.Append(" AND Admissions.CollegeName = @CollegeName");
                parameters.Add(new SqlParameter("@CollegeName", CollegeName));
            }

            if (!string.IsNullOrEmpty(Session))
            {
                sqlBuilder.Append(" AND Admissions.Session = @Session");
                parameters.Add(new SqlParameter("@Session", Session));
            }

            if (!string.IsNullOrEmpty(Courses))
            {
                sqlBuilder.Append(" AND Admissions.Course = @Courses");
                parameters.Add(new SqlParameter("@Courses", Courses));
            }

            sqlBuilder.Append(@"
                GROUP BY 
                    Admissions.Session,
                    Ledger.CollegeName,
                    Admissions.IDNo,
                    Admissions.StudentName,
                    Admissions.FatherName,
                    Admissions.Course,
                    Admissions.StudentMobileNo,
                    Admissions.FatherMobileNo,
                    Admissions.StudentStatus
            ");

            var results = await _context.Pendingresult
                .FromSqlRaw(sqlBuilder.ToString(), parameters.ToArray())
                .ToListAsync();

            using (var ms = new MemoryStream())
            {
                Document doc = new Document(PageSize.A4.Rotate(), 20f, 20f, 20f, 20f);
                PdfWriter.GetInstance(doc, ms);
                doc.Open();

                // Header with DateTime
                PdfPTable topRow = new PdfPTable(1) { WidthPercentage = 100 };
                topRow.AddCell(new PdfPCell(new Phrase(DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt"), FontFactory.GetFont("Helvetica", 10)))
                {
                    Border = Rectangle.NO_BORDER,
                    HorizontalAlignment = Element.ALIGN_LEFT
                });
                doc.Add(topRow);

                // Titles
                doc.Add(new Paragraph("All Privileged Colleges", FontFactory.GetFont("Helvetica-Bold", 14)) { Alignment = Element.ALIGN_CENTER });
                doc.Add(new Paragraph("LEDGER STATUS REPORT", FontFactory.GetFont("Helvetica-Bold", 12)) { Alignment = Element.ALIGN_CENTER });
                doc.Add(new Paragraph("\n"));

                // Summary Info Table
                PdfPTable info = new PdfPTable(4) { WidthPercentage = 100 };
                info.SetWidths(new float[] { 12, 38, 12, 38 });

                if (UseDateFilter == true)
                {
                    info.AddCell(CreateInfoCell("Date From:", true));
                    info.AddCell(CreateInfoCell(start.ToString("dd/MM/yyyy")));
                    info.AddCell(CreateInfoCell("Date To:", true));
                    info.AddCell(CreateInfoCell(end.ToString("dd/MM/yyyy")));
                }

                info.AddCell(CreateInfoCell("Ledger Name:", true));
                info.AddCell(CreateInfoCell("ALL"));
                info.AddCell(CreateInfoCell("", false));
                info.AddCell(CreateInfoCell("", false));

                doc.Add(info);

                // Course Row
                PdfPTable courseRow = new PdfPTable(8) { WidthPercentage = 100 };
                courseRow.SetWidths(new float[] { 3, 9, 3, 9, 3, 9, 7, 9 });

                courseRow.AddCell(CreateInfoCell("Course:", true));

                string courseDisplay = "ALL";
                if (UseDateFilter != true && !string.IsNullOrEmpty(Courses))
                {
                    courseDisplay = Courses;
                }
                courseRow.AddCell(CreateInfoCell(courseDisplay));

                courseRow.AddCell(CreateInfoCell("Batch:", true));
                courseRow.AddCell(CreateInfoCell("--"));
                courseRow.AddCell(CreateInfoCell("Semester:", true));
                courseRow.AddCell(CreateInfoCell("ALL"));
                courseRow.AddCell(CreateInfoCell("Total Students:", true));
                courseRow.AddCell(CreateInfoCell(results.Count.ToString()));

                doc.Add(courseRow);


                // Amount Row
                PdfPTable amountRow = new PdfPTable(6) { WidthPercentage = 100 };
                amountRow.SetWidths(new float[] { 3, 10, 3, 10, 2, 10 });
                amountRow.AddCell(CreateInfoCell("Total Debits:", true));
                amountRow.AddCell(CreateInfoCell(results.Sum(x => x.Debit ?? 0).ToString("F0")));
                amountRow.AddCell(CreateInfoCell("Total Credits:", true));
                amountRow.AddCell(CreateInfoCell(results.Sum(x => x.Credit ?? 0).ToString("F0")));
                amountRow.AddCell(CreateInfoCell("Balance:", true));
                amountRow.AddCell(CreateInfoCell(results.Sum(x => ((x.Debit ?? 0) - (x.Credit ?? 0))).ToString("F0")));
                doc.Add(amountRow);

                doc.Add(new Paragraph("\n"));

                // Main Table
                PdfPTable table = new PdfPTable(10) { WidthPercentage = 100 };
                table.SetWidths(new float[] { 6, 15, 15, 10, 10, 10, 10, 6, 6, 6 });
                string[] headers = { "IDNo", "Student Name", "Father Name", "Course", "Student Mobile", "Father Mobile", "Status", "Debit", "Credit", "Balance" };

                foreach (var head in headers)
                    table.AddCell(CreateTableCell(head, true));

                foreach (var row in results)
                {
                    table.AddCell(CreateTableCell(row.IDNo?.ToString() ?? ""));
                    table.AddCell(CreateTableCell(row.StudentName ?? ""));
                    table.AddCell(CreateTableCell(row.FatherName ?? ""));
                    table.AddCell(CreateTableCell(row.Course ?? ""));
                    table.AddCell(CreateTableCell(row.StudentMobileNo ?? ""));
                    table.AddCell(CreateTableCell(row.FatherMobileNo ?? ""));
                    table.AddCell(CreateTableCell(row.StudentStatus ?? ""));
                    table.AddCell(CreateTableCell((row.Debit ?? 0).ToString("F0")));
                    table.AddCell(CreateTableCell((row.Credit ?? 0).ToString("F0")));
                    table.AddCell(CreateTableCell(((row.Debit ?? 0) - (row.Credit ?? 0)).ToString("F0")));
                }

                doc.Add(table);
                doc.Close();

                var fileContent = ms.ToArray();
                Response.Headers.Add("Content-Disposition", "inline; filename=PendingFeeReport.pdf");
                return File(fileContent, "application/pdf");

            }
        }

        private PdfPCell CreateInfoCell(string text, bool bold = false)
        {
            return new PdfPCell(new Phrase(text, bold
                ? FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 9)
                : FontFactory.GetFont(FontFactory.HELVETICA, 9)))
            {
                Border = Rectangle.NO_BORDER,
                PaddingBottom = 4f,
                PaddingLeft = 1f,
                PaddingRight = 1f,
                HorizontalAlignment = Element.ALIGN_LEFT
            };
        }

        private PdfPCell CreateTableCell(string text, bool isHeader = false)
        {
            return new PdfPCell(new Phrase(text, FontFactory.GetFont("Helvetica", isHeader ? 9f : 8f, isHeader ? Font.BOLD : Font.NORMAL)))
            {
                Padding = 4f,
                HorizontalAlignment = Element.ALIGN_LEFT,
                VerticalAlignment = Element.ALIGN_MIDDLE,
                BackgroundColor = isHeader ? BaseColor.LIGHT_GRAY : BaseColor.WHITE
            };
        }
    }
}
