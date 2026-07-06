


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
        public IActionResult GetPendingInstallmentsByDate(
      DateTime? fromDate,
      DateTime? toDate,
      string showAll = null,
      string filterType = "includeLeft")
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
    A.FatherMobileNo,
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
)AND
(
    (
        @filterType = 'includeLeft'
        AND
        (
            (@fromDate IS NULL OR L.DateEntry >= @fromDate)
            AND
            (@toDate IS NULL OR L.DateEntry < DATEADD(DAY,1,@toDate))
        )
    )

    OR
    (
        @filterType = 'onlyLeft'
        AND L.LeftStatus = 'Left'
        AND
        (
            (@fromDate IS NULL OR L.LeftDate >= @fromDate)
            AND
            (@toDate IS NULL OR L.LeftDate < DATEADD(DAY,1,@toDate))
        )
    )

    OR
    (
        @filterType = 'noLeft'
        AND (L.LeftStatus IS NULL OR L.LeftStatus <> 'Left')
        AND
        (
            (@fromDate IS NULL OR L.DateEntry >= @fromDate)
            AND
            (@toDate IS NULL OR L.DateEntry < DATEADD(DAY,1,@toDate))
        )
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
    A.FatherMobileNo,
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
                    new SqlParameter("@toDate", (object)toDate ?? DBNull.Value), new SqlParameter("@filterType", filterType ?? "includeLeft"),
                    new SqlParameter("@showAll", showAll ?? "false"))
                .ToList();

            return View(pendingInstallments);
        }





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


        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> SendPendingFeeWhatsapp(
     string name,
     string mobile,
     decimal pendingFee)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(mobile))
                {
                    return Json(new
                    {
                        success = false,
                        message = "Mobile number is empty."
                    });
                }

                // Country code add if not already present
                mobile = mobile.Trim();

                if (!mobile.StartsWith("91"))
                {
                    mobile = "91" + mobile;
                }

                string webhookUrl =
                    $"https://bothook.io/v1/public/triggers/webhooks/7814fa18-96a6-4372-a1dd-486d25411d19" +
                    $"?Name={Uri.EscapeDataString(name ?? "")}" +
                    $"&MobileNo={Uri.EscapeDataString(mobile)}" +
                    $"&PendingFee={pendingFee}";

                using HttpClient client = new();

                var response = await client.GetAsync(webhookUrl);

                string responseContent =
                    await response.Content.ReadAsStringAsync();

                return Json(new
                {
                    success = response.IsSuccessStatusCode,
                    statusCode = (int)response.StatusCode,
                    responseText = responseContent,
                    webhookUrl = webhookUrl,   // Added
                    mobile = mobile,
                    name = name,
                    pendingFee = pendingFee
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message,
                    details = ex.ToString()
                });
            }
        }

    }
}
