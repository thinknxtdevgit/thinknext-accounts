using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ThinknextSoft.Dbcontext;
using ThinknextSoft.Models;

namespace ThinknextSoft.Controllers
{
    [Authorize]
    public class PrintController : Controller
    {
        private readonly AppDbcontext _context;


        public PrintController(AppDbcontext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult Daybook()
        {
            var model = new LedgerAdmissionViewModel
            {
                FeeHistorydate = new List<LedgerSummaryDto>()
            };
            return View(model);
        }
        [HttpGet]
        public IActionResult Print()
        {
            var model = new LedgerAdmissionViewModel
            {
                FeeHistorydate = new List<LedgerSummaryDto>()  
            };
            return View(model);
        }
        [HttpPost]
        public IActionResult CloseDay(DateTime date)
        {
            var userId = HttpContext.Session.GetString("UserID");

            var indiaTime = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(
        DateTime.UtcNow,
        "India Standard Time");

            var ledger = _context.Ledger
                .Where(x => x.DateEntry.HasValue && x.DateEntry.Value.Date == date.Date)
                .ToList();

            var totalCash = ledger
                .Where(x => x.ModeOfPayment == "Cash")
                .Sum(x => x.Credit ?? 0);

            var totalBank = ledger
                .Where(x => x.ModeOfPayment != "Cash")
                .Sum(x => x.Credit ?? 0);

            var previousDay = _context.DayClose
                .Where(x => x.Date < date.Date)
                .OrderByDescending(x => x.Date)
                .FirstOrDefault();

            decimal openingCash = previousDay?.ClosingCash ?? 0;
            decimal openingBank = previousDay?.ClosingBank ?? 0;

            var exists = _context.DayClose.FirstOrDefault(x => x.Date == date.Date);

            if (exists == null)
            {
                _context.DayClose.Add(new DayClose
                {
                    Date = date.Date,
                    IsClosed = true,

                    OpeningCash = openingCash,
                    OpeningBank = openingBank,

                    ClosingCash = totalCash,
                    ClosingBank = totalBank,

                    ClosedAt = indiaTime,
                    UserID = userId
                });
            }
            else
            {
                exists.IsClosed = true;
                exists.ClosingCash = totalCash;
                exists.ClosingBank = totalBank;
                exists.ClosedAt = indiaTime;
                exists.UserID = userId;
            }
           
            _context.SaveChanges();

            return Json(new { success = true });
        }
        public IActionResult SearchByDate(DateTime? StartDate, DateTime? EndDate)
        {

            //
           

            if (!StartDate.HasValue && !EndDate.HasValue)
            {
                TempData["ErrorMessage"] = "Select Start Date,End Date";
                return RedirectToAction("Print");
            }
            ViewBag.StartDate = StartDate;
            ViewBag.EndDate = EndDate;

            decimal openingCash = 0;
            decimal openingBank = 0;

            // =========================
            //  OPENING BALANCE + OLD LATE ENTRY
            // =========================
            if (StartDate.HasValue)
            {
                var startDateOnly = StartDate.Value.Date;

                var previousDay = _context.DayClose
                    .Where(x => x.Date < startDateOnly)
                    .OrderByDescending(x => x.Date)
                    .FirstOrDefault();

                openingCash = previousDay?.ClosingCash ?? 0;
                openingBank = previousDay?.ClosingBank ?? 0;

                // OLD LATE ENTRY (previous days)
                var lateEntriesOld = _context.Ledger
                    .Where(x => x.DateEntry.HasValue
                             && x.DateEntry.Value.Date < startDateOnly
                             && (x.IsLateEntry ?? false))
                    .ToList();

                openingCash += lateEntriesOld
                    .Where(x => x.ModeOfPayment == "Cash")
                    .Sum(x => x.Credit ?? 0);

                openingBank += lateEntriesOld
                    .Where(x => x.ModeOfPayment != "Cash")
                    .Sum(x => x.Credit ?? 0);
            }

            ViewBag.OpeningCash = openingCash;
            ViewBag.OpeningBank = openingBank;

            // =========================
            //  CHECK DAY CLOSED
            // =========================
            bool isClosed = false;
            if (StartDate.HasValue)
            {
                isClosed = _context.DayClose
                    .Any(x => x.Date == StartDate.Value.Date && x.IsClosed);
            }

            ViewBag.IsClosed = isClosed;

            // =========================
            //  LATE AMOUNT ONLY PREVIOUS DAY
            // =========================
            decimal lateCash = 0;
            decimal lateBank = 0;
            DateTime lateStartTime;

            if (StartDate.HasValue)
            {
                var startDateOnly = StartDate.Value.Date;

                // Previous day close
                var previousDay = _context.DayClose
                    .Where(x => x.Date < startDateOnly)
                    .OrderByDescending(x => x.Date)
                    .FirstOrDefault();

                if (previousDay != null)
                    lateStartTime = previousDay.ClosedAt ?? previousDay.Date; // Use previous day start if ClosedAt null
                else
                    lateStartTime = startDateOnly; // agar previous day close nahi hua

                // Sirf previous day ke late entries
                DateTime? previousDayDate = previousDay?.Date; // outside the query

                var lateEntries = _context.Ledger
                    .Where(x => x.DateEntry.HasValue &&
                                x.DateEntry.Value > lateStartTime &&
                                previousDayDate.HasValue &&
                                x.DateEntry.Value.Date == previousDayDate.Value) // Previous day only
                    .ToList();

                lateCash = lateEntries
                    .Where(x => x.ModeOfPayment == "Cash")
                    .Sum(x => x.Credit ?? 0);

                lateBank = lateEntries
                    .Where(x => x.ModeOfPayment != "Cash")
                    .Sum(x => x.Credit ?? 0);

                ViewBag.ClosedAt = previousDay?.ClosedAt ?? previousDay?.Date ?? startDateOnly;
            }

            ViewBag.LateCash = lateCash;
            ViewBag.LateBank = lateBank;


            ViewBag.IsClosed = isClosed;


            var ledgerQuery = _context.Ledger.AsQueryable();
            if (StartDate.HasValue)
            {
                var startOfDay = StartDate.Value.Date;
                ledgerQuery = ledgerQuery.Where(x => x.DateEntry.HasValue && x.DateEntry.Value >= startOfDay);
            }

          
            if (EndDate.HasValue)
            {
                var endOfDay = EndDate.Value.Date.AddDays(1).AddTicks(-1);
                ledgerQuery = ledgerQuery.Where(x => x.DateEntry.HasValue && x.DateEntry.Value <= endOfDay);
            }
          
            var history = ledgerQuery
                .OrderByDescending(x => x.DateEntry)
                .Select(x => new LedgerSummaryDto
                {
                    DateEntry = x.DateEntry,
                    IDNo = x.IDNo,
                    TransactionID = x.TransactionID,
                    ReceiptNo = x.ReceiptNo,
                    Debit = x.Debit,
                    ChequeDraftBank = x.ChequeDraftBank,
                    Credit = x.Credit,
                    ModeOfPayment = x.ModeOfPayment,
                    TransactionType = x.TransactionType,
                    StudentName = x.StudentName,
                    Course = x.Course,
                    LedgerName = x.LedgerName,
                    ChequeDraftNo = x.ChequeDraftNo,
                    ChequeDraftDate = x.ChequeDraftDate,
                    Semester = x.Semester,
                    Session = x.Session,
                    FatherName = x.FatherName,
                    IsCanceled = x.IsCanceled
                })
                .ToList();

            var totalDebit = history.Sum(x => x.Debit ?? 0);

            var totalCash = history
    .Where(x => x.ModeOfPayment == "Cash"
             || x.ModeOfPayment == "Cash and Cheque"
             || x.ModeOfPayment == "Cash and Draft")
    .Sum(x => (x.Credit ?? 0) + (x.OtherAmount ?? 0));

            var totalBank = history
                .Where(x => x.ModeOfPayment != "Cash"
                         && x.ModeOfPayment != "Cash and Cheque"
                         && x.ModeOfPayment != "Cash and Draft")
                .Sum(x => x.Credit ?? 0);

            var totalCredit = totalCash + totalBank;

          
            var transactionCount = history
    .Where(x => x.TransactionType == "Credit" && !string.IsNullOrWhiteSpace(x.ModeOfPayment))
    .Count();


            int totalCancelled = history.Count(x => x.IsCanceled == "Cancel");
            decimal totalCancelledAmount = history
                .Where(x => x.IsCanceled == "Cancel")
                .Sum(x => x.Credit ?? 0);
     
         
            var model = new LedgerAdmissionViewModel
            {
                FeeHistorydate = history,
                TotalDebit = totalDebit,
                TotalCredit = totalCredit,
                TotalCash = totalCash,
                TotalBank = totalBank,
                TransactionCount = transactionCount,
                TotalCancelled = totalCancelled, 
                TotalCancelledAmount = totalCancelledAmount
            };
            return View("Print", model);
        }



        public IActionResult Daybook(DateTime? StartDate, DateTime? EndDate)
        {

            //


            if (!StartDate.HasValue && !EndDate.HasValue)
            {
                TempData["ErrorMessage"] = "Select Start Date,End Date";
                return RedirectToAction("Daybook");
            }
            ViewBag.StartDate = StartDate;
            ViewBag.EndDate = EndDate;

            decimal openingCash = 0;
            decimal openingBank = 0;

            // =========================
            //  OPENING BALANCE + OLD LATE ENTRY
            // =========================
            if (StartDate.HasValue)
            {
                var startDateOnly = StartDate.Value.Date;

                var previousDay = _context.DayClose
                    .Where(x => x.Date < startDateOnly)
                    .OrderByDescending(x => x.Date)
                    .FirstOrDefault();

                openingCash = previousDay?.ClosingCash ?? 0;
                openingBank = previousDay?.ClosingBank ?? 0;

                // OLD LATE ENTRY (previous days)
                var lateEntriesOld = _context.Ledger
                    .Where(x => x.DateEntry.HasValue
                             && x.DateEntry.Value.Date < startDateOnly
                             && (x.IsLateEntry ?? false))
                    .ToList();

                openingCash += lateEntriesOld
                    .Where(x => x.ModeOfPayment == "Cash")
                    .Sum(x => x.Credit ?? 0);

                openingBank += lateEntriesOld
                    .Where(x => x.ModeOfPayment != "Cash")
                    .Sum(x => x.Credit ?? 0);
            }

            ViewBag.OpeningCash = openingCash;
            ViewBag.OpeningBank = openingBank;

            // =========================
            //  CHECK DAY CLOSED
            //// =========================
            //bool isClosed = false;
            //if (StartDate.HasValue)
            //{
            //    isClosed = _context.DayClose
            //        .Any(x => x.Date == StartDate.Value.Date && x.IsClosed);
            //}

            //ViewBag.IsClosed = isClosed;

            // =========================
            //  LATE AMOUNT ONLY PREVIOUS DAY
            // =========================
            decimal lateCash = 0;
            decimal lateBank = 0;
            DateTime lateStartTime;

            if (StartDate.HasValue)
            {
                var startDateOnly = StartDate.Value.Date;

                // Previous day close
                var previousDay = _context.DayClose
                    .Where(x => x.Date < startDateOnly)
                    .OrderByDescending(x => x.Date)
                    .FirstOrDefault();

                if (previousDay != null)
                    lateStartTime = previousDay.ClosedAt ?? previousDay.Date; // Use previous day start if ClosedAt null
                else
                    lateStartTime = startDateOnly; // agar previous day close nahi hua

                // Sirf previous day ke late entries
                DateTime? previousDayDate = previousDay?.Date; // outside the query

                var lateEntries = _context.Ledger
                    .Where(x => x.DateEntry.HasValue &&
                                x.DateEntry.Value > lateStartTime &&
                                previousDayDate.HasValue &&
                                x.DateEntry.Value.Date == previousDayDate.Value) // Previous day only
                    .ToList();

                lateCash = lateEntries
                    .Where(x => x.ModeOfPayment == "Cash")
                    .Sum(x => x.Credit ?? 0);

                lateBank = lateEntries
                    .Where(x => x.ModeOfPayment != "Cash")
                    .Sum(x => x.Credit ?? 0);

                ViewBag.ClosedAt = previousDay?.ClosedAt ?? previousDay?.Date ?? startDateOnly;
            }

            ViewBag.LateCash = lateCash;
            ViewBag.LateBank = lateBank;


            //ViewBag.IsClosed = isClosed;


            var ledgerQuery = _context.Ledger.AsQueryable();
            if (StartDate.HasValue)
            {
                var startOfDay = StartDate.Value.Date;
                ledgerQuery = ledgerQuery.Where(x => x.DateEntry.HasValue && x.DateEntry.Value >= startOfDay);
            }


            if (EndDate.HasValue)
            {
                var endOfDay = EndDate.Value.Date.AddDays(1).AddTicks(-1);
                ledgerQuery = ledgerQuery.Where(x => x.DateEntry.HasValue && x.DateEntry.Value <= endOfDay);
            }

            var history = ledgerQuery
                .OrderByDescending(x => x.DateEntry)
                .Select(x => new LedgerSummaryDto
                {
                    DateEntry = x.DateEntry,
                    IDNo = x.IDNo,
                    TransactionID = x.TransactionID,
                    ReceiptNo = x.ReceiptNo,
                    Debit = x.Debit,
                    ChequeDraftBank = x.ChequeDraftBank,
                    Credit = x.Credit,
                    ModeOfPayment = x.ModeOfPayment,
                    TransactionType = x.TransactionType,
                    StudentName = x.StudentName,
                    Course = x.Course,
                    LedgerName = x.LedgerName,
                    ChequeDraftNo = x.ChequeDraftNo,
                    ChequeDraftDate = x.ChequeDraftDate,
                    Semester = x.Semester,
                    Session = x.Session,
                    FatherName = x.FatherName,
                    IsCanceled = x.IsCanceled
                })
                .ToList();

            var totalDebit = history.Sum(x => x.Debit ?? 0);

            var totalCash = history
    .Where(x => x.ModeOfPayment == "Cash"
             || x.ModeOfPayment == "Cash and Cheque"
             || x.ModeOfPayment == "Cash and Draft")
    .Sum(x => (x.Credit ?? 0) + (x.OtherAmount ?? 0));

            var totalBank = history
                .Where(x => x.ModeOfPayment != "Cash"
                         && x.ModeOfPayment != "Cash and Cheque"
                         && x.ModeOfPayment != "Cash and Draft")
                .Sum(x => x.Credit ?? 0);

            var totalCredit = totalCash + totalBank;


            var transactionCount = history
    .Where(x => x.TransactionType == "Credit" && !string.IsNullOrWhiteSpace(x.ModeOfPayment))
    .Count();


            int totalCancelled = history.Count(x => x.IsCanceled == "Cancel");
            decimal totalCancelledAmount = history
                .Where(x => x.IsCanceled == "Cancel")
                .Sum(x => x.Credit ?? 0);


            var model = new LedgerAdmissionViewModel
            {
                FeeHistorydate = history,
                TotalDebit = totalDebit,
                TotalCredit = totalCredit,
                TotalCash = totalCash,
                TotalBank = totalBank,
                TransactionCount = transactionCount,
                TotalCancelled = totalCancelled,
                TotalCancelledAmount = totalCancelledAmount
            };
            return View("Daybook", model);
        }
    }
}
