using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
using AspNetCore.Reporting;
using ThinknextSoft.Dbcontext;
using ThinknextSoft.Models;
using Microsoft.AspNetCore.Authorization;

namespace ThinknextSoft.Controllers
{
    [Authorize]
    public class AccountReportController : Controller
    {
        private readonly AppDbcontext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AccountReportController(AppDbcontext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;

            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(); // Optional: form page with ID input
        }
        [HttpGet]
        public async Task<IActionResult> Print(long idNo)
        {
            var ledgerEntries = await _context.Ledger
                .Where(l => l.IDNo == idNo)
                .OrderBy(l => l.DateEntry)
                .ToListAsync();

            if (ledgerEntries.Count == 0)
                return Content("No ledger records found.");

            var student = await _context.Admissions.FirstOrDefaultAsync(a => a.IDNo == idNo);
            if (student == null)
                return Content("Student not found.");

            string reportPath = Path.Combine(_webHostEnvironment.WebRootPath, "Reports", "LedgerReport.rdlc");
            if (!System.IO.File.Exists(reportPath))
                return Content("RDLC report file not found.");

            DataTable dt = new DataTable("DataSet1");
            dt.Columns.Add("DateEntry");
            dt.Columns.Add("ReceiptNo");
            dt.Columns.Add("Particulars");
            dt.Columns.Add("Debit");
            dt.Columns.Add("Credit");
            dt.Columns.Add("Balance");

            int runningBalance = 0, totalDebit = 0, totalCredit = 0;

            foreach (var item in ledgerEntries)
            {
                int debit = item.Debit ?? 0;
                int credit = item.Credit ?? 0;
                runningBalance += debit - credit;
                totalDebit += debit;
                totalCredit += credit;

                dt.Rows.Add(
                    item.DateEntry?.ToString("dd/MM/yyyy") ?? "",
                    item.ReceiptNo?.ToString() ?? "",
                    item.Particulars ?? "",
                    debit.ToString(),
                    credit.ToString(),
                    runningBalance.ToString()
                );
            }

            var parameters = new Dictionary<string, string>
    {
        { "Name", student.StudentName ?? "" },
        { "FatherName", student.FatherName ?? "" },
        { "Course", student.Course ?? "" },
        { "Session", student.Session ?? "" },
        { "IDNo", student.IDNo.ToString() },
        { "TotalDebit", totalDebit.ToString() },
        { "TotalCredit", totalCredit.ToString() },
        { "TotalBalance", runningBalance.ToString() },
        { "CurrentDate", DateTime.Now.ToString("dd/MM/yyyy") },
        { "CurrentTime", DateTime.Now.ToString("hh:mm tt") }
    };

            var report = new LocalReport(reportPath);
            report.AddDataSource("DataSet1", dt);
            var result = report.Execute(RenderType.Pdf, 1, parameters);

            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";
            Response.Headers.Add("Content-Disposition", $"inline; filename=Ledger_{Guid.NewGuid()}.pdf");

            return File(result.MainStream, "application/pdf");
        }

    }
}
