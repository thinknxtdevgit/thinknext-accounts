


using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using ThinknextSoft.Dbcontext;
using ThinknextSoft.Models;

using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Authorization;

namespace ThinknextSoft.Controllers
{
    [Authorize]
    public class ReportsController : Controller
    {
        private readonly AppDbcontext _context;

        public ReportsController(AppDbcontext context)
        {
            _context = context;
        }


        //    public IActionResult GetPendingInstallmentsByDate(DateTime? fromDate, DateTime? toDate, string showAll = null)
        //    {
        //        // Display dates in view
        //        ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
        //        ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");

        //        // SQL query
        //        string sql = @"
        //   SELECT 
        //        L.IDNo,
        //        L.StudentName,
        //        L.FatherName,
        //        L.Course,
        //        SUM(ISNULL(L.Debit, 0)) AS TotalDebit,
        //        SUM(ISNULL(L.Credit, 0)) AS TotalCredit,
        //        SUM(ISNULL(L.Debit, 0)) - SUM(ISNULL(L.Credit, 0)) AS PendingFee,
        //        MAX(L.DateEntry) AS LastTransactionDate
        //    FROM Ledger L
        //    WHERE 
        //        ( @showAll = 'true' 
        //          OR (@fromDate IS NULL OR L.DateEntry >= @fromDate)
        //          AND (@toDate IS NULL OR L.DateEntry <= @toDate) )
        //        AND (
        //             L.FeeCategory = 'Fee'
        //             OR L.OnAccountOf LIKE '%Training Fee%'
        //             OR L.Particulars LIKE '%Training Fee%'
        //        )
        //    GROUP BY 
        //        L.IDNo,
        //        L.StudentName,
        //        L.FatherName,
        //        L.Course
        //    HAVING 
        //        SUM(ISNULL(L.Debit, 0)) - SUM(ISNULL(L.Credit, 0)) > 0
        //    ORDER BY 
        //        PendingFee DESC;
        //";

        //        var pendingInstallments = _context.PendingFeeDTO
        //            .FromSqlRaw(sql,
        //                new SqlParameter("@fromDate", (object)fromDate ?? DBNull.Value),
        //                new SqlParameter("@toDate", (object)toDate ?? DBNull.Value),
        //                new SqlParameter("@showAll", showAll ?? "false"))
        //            .ToList();

        //        return View(pendingInstallments);
        //    }


        public IActionResult GetPendingInstallmentsByDate(DateTime? fromDate, DateTime? toDate, string showAll = null)
        {
            // First load → No data should be shown
            if (!fromDate.HasValue && !toDate.HasValue && showAll == null)
            {
                ViewBag.FromDate = null;
                ViewBag.ToDate = null;
                return View(new List<PendingFeeDTO>());
            }

            // Display dates in view
            ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
            ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");

            string sql = @"
SELECT 
    L.Session,
    L.IDNo,
    L.StudentName,
    L.FatherName,
    L.Course,
 A.TrainingMode,
    E.Course AS EnquiryCourse,

    A.StudentMobileNo,
    E.WhatsAppNumber,
    A.EmailID,

    E.PursingStatus,
    A.StudentCollegeName,
    A.AdmissionDate,
    A.TrainingBatch,

    SUM(ISNULL(L.Debit, 0)) AS TotalDebit,
    SUM(ISNULL(L.Credit, 0)) AS TotalCredit,

    SUM(ISNULL(L.Debit, 0)) - SUM(ISNULL(L.Credit, 0)) AS PendingFee,

    MAX(L.DateEntry) AS LastTransactionDate

FROM Ledger L

LEFT JOIN
(
    SELECT *
    FROM
    (
        SELECT *,
        ROW_NUMBER() OVER(PARTITION BY IDNo ORDER BY AdmissionDate DESC) AS rn
        FROM Admissions
    ) A1
    WHERE rn = 1
) A
ON L.IDNo = A.IDNo


LEFT JOIN
(
    SELECT *
    FROM
    (
        SELECT *,
        ROW_NUMBER() OVER(PARTITION BY MobileNumber ORDER BY EnquiryNo  DESC) AS rn
        FROM Enquiries
    ) E1
    WHERE rn = 1
) E
ON A.StudentMobileNo = E.MobileNumber


WHERE 
(
    @showAll = 'true'
    OR
    (
        (@fromDate IS NULL OR L.DateEntry >= @fromDate)
        AND
        (@toDate IS NULL OR L.DateEntry < DATEADD(DAY,1,@toDate))
    )
)


AND
(
    L.FeeCategory = 'Fee'
    OR L.OnAccountOf LIKE '%Training Fee%'
    OR L.Particulars LIKE '%Training Fee%'
)


GROUP BY

    L.Session,
    L.IDNo,
    L.StudentName,
    L.FatherName,
    L.Course,
    A.TrainingMode,

    E.Course,

   A.StudentMobileNo,
    E.WhatsAppNumber,
    A.EmailID,

    E.PursingStatus,
    A.StudentCollegeName,
    A.AdmissionDate,
    A.TrainingBatch


HAVING

    SUM(ISNULL(L.Debit,0)) 
    -
    SUM(ISNULL(L.Credit,0)) > 0.01


ORDER BY PendingFee ASC;
"; var pendingInstallments = _context.PendingFeeDTO
                .FromSqlRaw(sql,
                    new SqlParameter("@fromDate", (object)fromDate ?? DBNull.Value),
                    new SqlParameter("@toDate", (object)toDate ?? DBNull.Value),
                    new SqlParameter("@showAll", showAll ?? "false"))
                .ToList();

            return View(pendingInstallments);
        }







        //public async Task<IActionResult> GetAllInstallmentStatus(int? days)
        //{
        //    if (days == null)
        //        return View(new List<InstallmentStatusDto>());

        //    DateTime today = DateTime.Today;

        //    // ✔ Only DEBIT rows contain real installment schedule
        //    var ledgerRows = await _context.Ledger
        //        .Where(x =>
        //            !string.IsNullOrWhiteSpace(x.NextDateInstallment) &&
        //            x.Debit > 0
        //        )
        //        .ToListAsync();

        //    var admissionData = await _context.Admissions
        //        .Select(a => new { a.IDNo, a.StudentMobileNo })
        //        .ToListAsync();

        //    var resultList = new List<InstallmentStatusDto>();

        //    foreach (var row in ledgerRows)
        //    {
        //        // Split installment info
        //        var names = (row.InstallmentName ?? "")
        //            .Split(',', StringSplitOptions.RemoveEmptyEntries)
        //            .Select(x => x.Trim()).ToList();

        //        var dates = (row.NextDateInstallment ?? "")
        //            .Split(',', StringSplitOptions.RemoveEmptyEntries)
        //            .Select(x => x.Trim()).ToList();

        //        var debits = (row.InstallmentPaid ?? "")
        //            .Split(',', StringSplitOptions.RemoveEmptyEntries)
        //            .Select(x => decimal.TryParse(x.Trim(), out var d) ? d : 0)
        //            .ToList();

        //        int count = Math.Max(names.Count, Math.Max(dates.Count, debits.Count));

        //        string mobile = admissionData
        //            .FirstOrDefault(x => x.IDNo == row.IDNo)?.StudentMobileNo ?? "";

        //        string lastName = names.FirstOrDefault() ?? "";

        //        // Fetch ALL credit transactions for this student
        //        var allCredits = await _context.Ledger
        //            .Where(c => c.IDNo == row.IDNo && c.Credit > 0)
        //            .ToListAsync();

        //        for (int i = 0; i < count; i++)
        //        {
        //            var inst = i < names.Count ? names[i] : lastName;
        //            if (!string.IsNullOrWhiteSpace(inst))
        //                lastName = inst;

        //            var dateString = i < dates.Count ? dates[i] : "";
        //            DateTime instDate = DateTime.TryParse(dateString, out var dt)
        //                ? dt : today;

        //            decimal debit = i < debits.Count ? debits[i] : 0;

        //            if (debit == 0)
        //                continue;

        //            // SUM only credits of this installment
        //            decimal credit = allCredits
        //                .Where(c =>
        //                    !string.IsNullOrEmpty(c.InstallmentName) &&
        //                    c.InstallmentName.Contains(inst, StringComparison.OrdinalIgnoreCase))
        //                .Sum(c => c.Credit ?? 0);

        //            decimal pending = debit - credit;

        //            if (pending <= 0)
        //                continue;

        //            resultList.Add(new InstallmentStatusDto
        //            {
        //                IDNo = Convert.ToInt64(row.IDNo),
        //                StudentName = row.StudentName,
        //                FatherName = row.FatherName,
        //                Course = row.Course,
        //                Installment = inst,
        //                Date = instDate.ToString("yyyy-MM-dd"),
        //                Debit = debit,
        //                Credit = credit,
        //                Pending = pending,
        //                StudentMobileNo = mobile
        //            });
        //        }
        //    }

        //    // Filter pending installments
        //    var pendingInst = resultList.Where(x => x.Pending > 0).ToList();

        //    List<InstallmentStatusDto> finalData;

        //    if (days == -1)
        //    {
        //        // Expired installments
        //        finalData = pendingInst
        //            .Where(x => DateTime.Parse(x.Date) < today)
        //            .OrderBy(x => x.Date)
        //            .ToList();
        //    }
        //    else
        //    {
        //        // Upcoming installments
        //        DateTime toDate = today.AddDays(days.Value);
        //        finalData = pendingInst
        //            .Where(x =>
        //                DateTime.Parse(x.Date) >= today &&
        //                DateTime.Parse(x.Date) <= toDate)
        //            .OrderBy(x => x.Date)
        //            .ToList();
        //    }

        //    return View(finalData);
        //}






        public async Task<IActionResult> GetAllInstallmentStatus(int? days)
        {
            if (days == null)
                return View(new List<InstallmentStatusDto>());

            DateTime today = DateTime.Today;

            var ledger = await _context.Ledger.ToListAsync();

            var admissions = await _context.Admissions
                .Select(a => new { a.IDNo, a.StudentMobileNo })
                .ToListAsync();

            var result = new List<InstallmentStatusDto>();


            // ---------------------- Helper Function ----------------------
            bool IsSameInstallment(string debitInst, string creditInst)
            {
                if (string.IsNullOrEmpty(debitInst) || string.IsNullOrEmpty(creditInst))
                    return false;

                debitInst = debitInst.ToLower().Trim();
                creditInst = creditInst.ToLower().Trim();

                debitInst = debitInst.Replace("installment", "").Trim();
                creditInst = creditInst.Replace("installment", "").Trim();

                return debitInst == creditInst;   // Exact match only
            }
            // -------------------------------------------------------------


            // All debit rows
            var debitRows = ledger
                .Where(x => x.Debit > 0 && !string.IsNullOrWhiteSpace(x.InstallmentName))
                .ToList();

            foreach (var dr in debitRows)
            {
                string[] instNames =
                    dr.InstallmentName.Split(',', StringSplitOptions.RemoveEmptyEntries);

                string[] instDates =
                    dr.NextDateInstallment?.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    ?? new string[instNames.Length];

                string[] debitParts =
                    dr.InstallmentPaid?.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    ?? new string[instNames.Length];

                for (int i = 0; i < instNames.Length; i++)
                {
                    string inst = instNames[i].Trim();

                    // Debit amount (safe)
                    decimal instDebit;
                    if (debitParts.Length > i && decimal.TryParse(debitParts[i], out var parsedDebit))
                        instDebit = parsedDebit;
                    else
                        instDebit = dr.Debit ?? 0;

                    // Date (safe)
                    DateTime instDate =
                        (instDates.Length > i && DateTime.TryParse(instDates[i], out var dt))
                        ? dt : today;

                    // All credit rows for this student
                    var credits = ledger
                        .Where(x => x.IDNo == dr.IDNo && x.Credit > 0)
                        .ToList();

                    // FIXED: Exact installment matching
                    decimal instCredit = credits
                        .Where(c => IsSameInstallment(inst, c.InstallmentName))
                        .Sum(c => c.Credit ?? 0);

                    decimal pending = instDebit - instCredit;

                    if (pending <= 0)
                        continue;

                    result.Add(new InstallmentStatusDto
                    {
                        IDNo = Convert.ToInt64(dr.IDNo),
                        StudentName = dr.StudentName,
                        FatherName = dr.FatherName,
                        Course = dr.Course,
                        Installment = inst,
                        Date = instDate.ToString("yyyy-MM-dd"),
                        Debit = instDebit,
                        Credit = instCredit,
                        Pending = pending,
                        StudentMobileNo = admissions.FirstOrDefault(a => a.IDNo == dr.IDNo)?.StudentMobileNo ?? ""
                    });
                }
            }

            // final filter
            List<InstallmentStatusDto> finalData;

            if (days == -1)
            {
                finalData = result
                    .Where(x => DateTime.Parse(x.Date) < today)
                    .OrderBy(x => x.Date)
                    .ToList();
            }
            else
            {
                DateTime toDate = today.AddDays(days.Value);
                finalData = result
                    .Where(x => DateTime.Parse(x.Date) >= today && DateTime.Parse(x.Date) <= toDate)
                    .OrderBy(x => x.Date)
                    .ToList();
            }

            return View(finalData);
        }


    }
}
