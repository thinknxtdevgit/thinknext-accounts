using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Data.Common;
using System.Linq;
using System.Net;
using ThinknextSoft.Dbcontext;
using ThinknextSoft.Models;
using System.Data;
using Microsoft.Data.SqlClient;
using Org.BouncyCastle.Utilities.Collections;
using Microsoft.AspNetCore.Authorization;

namespace ThinknextSoft.Controllers
{
    [DynamicAuthorize]
    public class CreditDebitFeeController : Controller
    {
        private readonly AppDbcontext _context;


        public CreditDebitFeeController(AppDbcontext context)
        {
            _context = context;
        }

        public void LoadInstallmentName()
        {
        }
        [HttpPost]
        public async Task<IActionResult> Find(Ledger ledger)
        {
            double id = ledger.IDNo ?? 0;
            if (IsDayClosed())
            {
                TempData["ErrorMessage"] = "Day already closed. You cannot open or modify records.";
                return RedirectToAction("CreditDebitFee", new { idNo = ledger.IDNo });
            }
            if (ledger.IDNo == null || ledger.IDNo == 0)
            {
                ViewBag.Message = " ID No!";
                LoadBankNames();
                LoadInstallmentName();

                return View("CreditDebitFee", new LedgerAdmissionViewModel
                {
                    Ledger = new Ledger
                    {
                        IDNo = ledger.IDNo,
                        OnAccountOf = "Training Fee",
                        ModeOfPayment = "Cash",
                        ChequeDraftDate = DateTime.Today.ToString("yyyy-MM-dd")
                    }
                });
            }

            // Admission or Ledger history lana
            var admission = await _context.Admissions
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.IDNo == id);

            var history = await _context.Ledger
                .Where(x => x.IDNo == id)
                .AsNoTracking()
                .ToListAsync();

            // Base ledger find (comma common vale latest)
            var baseLedger = history
                .Where(l => !string.IsNullOrEmpty(l.InstallmentName) && l.InstallmentName.Contains(","))
                .OrderByDescending(l => l.DateEntry)
                .FirstOrDefault() ?? history
                .OrderByDescending(l => l.DateEntry)
                .FirstOrDefault();

            var model = new LedgerAdmissionViewModel
            {
                Ledger = ledger ?? new Ledger(),
                Admission = admission ?? new Admission(),
                FeeHistory = history,
                Installments = new List<InstallmentViewModel>()
            };

            // Semester blank hai to assign karo
            if (string.IsNullOrEmpty(model.Ledger.Semester) && baseLedger != null)
                model.Ledger.Semester = baseLedger.Semester;

            // ab Installmentsko dono formats mai handle kare
            if (baseLedger != null)
            {
                if (baseLedger.InstallmentName != null && baseLedger.InstallmentName.Contains(","))
                {
                    // old  format (comma separated)
                    var names = (baseLedger.InstallmentName ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries);
                    var paid = (baseLedger.InstallmentPaid ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries);
                    var dates = (baseLedger.NextDateInstallment ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries);

                    for (int i = 0; i < names.Length; i++)
                    {
                        string name = names[i].Trim();
                        string paidVal = i < paid.Length ? paid[i].Trim() : "0";
                        string nextDate = i < dates.Length ? dates[i].Trim() : "";

                        decimal totalPaid = history
                            .Where(h => h.InstallmentName != null && h.InstallmentName.Contains(name) && h.Credit.HasValue)
                            .Sum(h => (decimal)h.Credit.Value);

                        decimal expected = decimal.TryParse(paidVal, out var expAmt) ? expAmt : 0;
                        decimal remaining = expected - totalPaid;
                        if (remaining < 0) remaining = 0;

                        model.Installments.Add(new InstallmentViewModel
                        {
                            InstallmentName = name,
                            InstallmentPaid = expected.ToString(),
                            PaidAmount = totalPaid.ToString(),
                            NextDateInstallment = nextDate,
                            RemainingAmountInstallment = remaining.ToString(),
                            IsCompleted = remaining <= 0
                        });
                    }
                }
                else
                {
                    //  new format (har Installment alag row mai)
                    var grouped = history
                        .Where(h => !string.IsNullOrEmpty(h.InstallmentName))
                        .GroupBy(h => h.InstallmentName);

                    foreach (var grp in grouped)
                    {
                        string name = grp.Key;
                        decimal totalCredit = grp.Where(g => g.Credit.HasValue).Sum(g => (decimal)g.Credit.Value);
                        decimal expectedAmount = grp.Where(g => g.Debit.HasValue).Sum(g => (decimal)g.Debit.Value);
                        string nextDate = grp.Max(g => g.NextDateInstallment);

                        decimal remaining = expectedAmount - totalCredit;
                        if (remaining < 0) remaining = 0;

                        model.Installments.Add(new InstallmentViewModel
                        {
                            InstallmentName = name,
                            InstallmentPaid = expectedAmount.ToString(),  //  Debit = expected
                            PaidAmount = totalCredit.ToString(),          //  Credit = paid
                            NextDateInstallment = nextDate,
                            RemainingAmountInstallment = remaining.ToString(), //  Remaining show in both formats
                            IsCompleted = remaining <= 0
                        });
                    }
                }
            }

            // Receipt No set karna
            int lastReceiptNo = _context.Ledger
                .Where(x => x.ReceiptNo != null)
                .Max(x => (int?)x.ReceiptNo) ?? 0;

            model.Ledger.ReceiptNo = lastReceiptNo + 1;
            model.Ledger.DateEntry = null;

            if (string.IsNullOrEmpty(model.Ledger.OnAccountOf))
                model.Ledger.OnAccountOf = "Training Fee";

            if (string.IsNullOrEmpty(model.Ledger.ModeOfPayment))
                model.Ledger.ModeOfPayment = "Cash";

            LoadBankNames();
            LoadInstallmentName();

            return View("CreditDebitFee", model);
        }

        // Add this method to CreditDebitFeeController.cs
        [HttpPost]
        public async Task<IActionResult> PrintByIDNo(Ledger ledger)
        {
            if (ledger.IDNo == null || ledger.IDNo == 0)
            {
                TempData["ErrorMessage"] = "Please enter ID No!";
                return RedirectToAction("CreditDebitFee");
            }

            // Fetch all required data directly from database (same as Find method)
            double id = ledger.IDNo ?? 0;

            // Admission details
            var admission = await _context.Admissions
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.IDNo == id);

            // Ledger history
            var history = await _context.Ledger
                .Where(x => x.IDNo == id)
                .AsNoTracking()
                .ToListAsync();

            if (!history.Any() && admission == null)
            {
                TempData["ErrorMessage"] = "No record found for the given ID!";
                return RedirectToAction("CreditDebitFee");
            }

            // Base ledger find (same logic as Find method)
            var baseLedger = history
                .Where(l => !string.IsNullOrEmpty(l.InstallmentName) && l.InstallmentName.Contains(","))
                .OrderByDescending(l => l.DateEntry)
                .FirstOrDefault() ?? history
                .OrderByDescending(l => l.DateEntry)
                .FirstOrDefault();

            // Prepare installments (same logic as Find method)
            var installments = new List<InstallmentViewModel>();

            if (baseLedger != null)
            {
                if (baseLedger.InstallmentName != null && baseLedger.InstallmentName.Contains(","))
                {
                    // old format (comma separated)
                    var names = (baseLedger.InstallmentName ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries);
                    var paid = (baseLedger.InstallmentPaid ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries);
                    var dates = (baseLedger.NextDateInstallment ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries);

                    for (int i = 0; i < names.Length; i++)
                    {
                        string name = names[i].Trim();
                        string paidVal = i < paid.Length ? paid[i].Trim() : "0";
                        string nextDate = i < dates.Length ? dates[i].Trim() : "";

                        decimal totalPaid = history
                            .Where(h => h.InstallmentName != null && h.InstallmentName.Contains(name) && h.Credit.HasValue)
                            .Sum(h => (decimal)h.Credit.Value);

                        decimal expected = decimal.TryParse(paidVal, out var expAmt) ? expAmt : 0;
                        decimal remaining = expected - totalPaid;
                        if (remaining < 0) remaining = 0;

                        installments.Add(new InstallmentViewModel
                        {
                            InstallmentName = name,
                            InstallmentPaid = expected.ToString(),
                            PaidAmount = totalPaid.ToString(),
                            NextDateInstallment = nextDate,
                            RemainingAmountInstallment = remaining.ToString(),
                            IsCompleted = remaining <= 0
                        });
                    }
                }
                else
                {
                    // new format (each installment in separate row)
                    var grouped = history
                        .Where(h => !string.IsNullOrEmpty(h.InstallmentName))
                        .GroupBy(h => h.InstallmentName);

                    foreach (var grp in grouped)
                    {
                        string name = grp.Key;
                        //decimal totalCredit = grp.Where(g => g.Credit.HasValue).Sum(g => (decimal)g.Credit.Value);
                        decimal groupTotalCredit = grp.Where(g => g.Credit.HasValue)
                               .Sum(g => (decimal)g.Credit.Value);
                        decimal expectedAmount = grp.Where(g => g.Debit.HasValue).Sum(g => (decimal)g.Debit.Value);
                        string nextDate = grp.Max(g => g.NextDateInstallment);

                        decimal remaining = expectedAmount - groupTotalCredit;
                        if (remaining < 0) remaining = 0;

                        installments.Add(new InstallmentViewModel
                        {
                            InstallmentName = name,
                            InstallmentPaid = expectedAmount.ToString(),
                            PaidAmount = groupTotalCredit.ToString(),
                            NextDateInstallment = nextDate,
                            RemainingAmountInstallment = remaining.ToString(),
                            IsCompleted = remaining <= 0
                        });
                    }
                }
            }

            // Calculate totals (same as in view)
            decimal totalDebit = history.Sum(x => x.Debit ?? 0);
            decimal totalCredit = history.Sum(x => x.Credit ?? 0);
            decimal balance = totalDebit - totalCredit;

            // Generate PDF
            var stream = GenerateFullReportPdf(admission, history, installments, totalDebit, totalCredit, balance);
            Response.Headers.Add("Content-Disposition", "inline; filename=Student_Account_Report.pdf");
            return File(stream.ToArray(), "application/pdf");
        }

        private MemoryStream GenerateFullReportPdf(Admission admission, List<Ledger> history,
            List<InstallmentViewModel> installments, decimal totalDebit, decimal totalCredit, decimal balance)
        {
            var ms = new MemoryStream();
            Document doc = new Document(PageSize.A4, 40, 40, 40, 40);
            PdfWriter.GetInstance(doc, ms).CloseStream = false;
            doc.Open();

            var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
            var subTitleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);
            var normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);
            var boldFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
            var smallFont = FontFactory.GetFont(FontFactory.HELVETICA, 9);

            // === Header with Logo ===
            PdfPTable headerTable = new PdfPTable(2);
            headerTable.WidthPercentage = 100;
            headerTable.SetWidths(new float[] { 20, 80 });

            // Logo
            string logoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "ThinkNEXT Systems Pvt. Ltd..jpg");
            if (System.IO.File.Exists(logoPath))
            {
                var logo = iTextSharp.text.Image.GetInstance(logoPath);
                logo.ScaleAbsolute(130f, 130f);
                PdfPCell logoCell = new PdfPCell(logo)
                {
                    Border = Rectangle.NO_BORDER,
                    HorizontalAlignment = Element.ALIGN_LEFT,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    PaddingBottom = 5
                };
                headerTable.AddCell(logoCell);
            }
            else
            {
                headerTable.AddCell(new PdfPCell(new Phrase("")) { Border = Rectangle.NO_BORDER });
            }

            // Title
            PdfPCell titleCell = new PdfPCell();
            titleCell.Border = Rectangle.NO_BORDER;
            titleCell.HorizontalAlignment = Element.ALIGN_CENTER;
            titleCell.VerticalAlignment = Element.ALIGN_MIDDLE;

            Paragraph titlePara = new Paragraph("ThinkNEXT Systems Private Limited", titleFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 2
            };
            titleCell.AddElement(titlePara);

            Paragraph addressPara = new Paragraph("S.C.F. 113, TF, Sector-65, Phase-11, Mohali (Chandigarh)", normalFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 5
            };
            titleCell.AddElement(addressPara);

            headerTable.AddCell(titleCell);
            doc.Add(headerTable);

            // Report Title
            doc.Add(new Paragraph("STUDENT ACCOUNT DETAILS REPORT", subTitleFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingBefore = 10f,
                SpacingAfter = 15f
            });

            // === Student Information Section ===
            if (admission != null)
            {
                PdfPTable studentInfoTable = new PdfPTable(4);
                studentInfoTable.WidthPercentage = 100;
                studentInfoTable.SpacingBefore = 10f;
                studentInfoTable.SpacingAfter = 15f;
                studentInfoTable.SetWidths(new float[] { 20, 30, 20, 30 });

                void AddStudentRow(string label1, string value1, string label2, string value2)
                {
                    studentInfoTable.AddCell(new PdfPCell(new Phrase(label1, boldFont))
                    {
                        Border = Rectangle.NO_BORDER,
                        PaddingBottom = 6f
                    });
                    studentInfoTable.AddCell(new PdfPCell(new Phrase(value1 ?? "", normalFont))
                    {
                        Border = Rectangle.BOTTOM_BORDER,
                        PaddingBottom = 6f
                    });
                    studentInfoTable.AddCell(new PdfPCell(new Phrase(label2, boldFont))
                    {
                        Border = Rectangle.NO_BORDER,
                        PaddingBottom = 6f
                    });
                    studentInfoTable.AddCell(new PdfPCell(new Phrase(value2 ?? "", normalFont))
                    {
                        Border = Rectangle.BOTTOM_BORDER,
                        PaddingBottom = 6f
                    });
                }
                //AddStudentRow("ID No:", admission.IDNo.ToString(),"Student Name:", admission.StudentName ?? "");
                AddStudentRow("ID No:", admission.IDNo.ToString() ?? "", "Student Name:", admission.StudentName ?? "");
                AddStudentRow("Father Name:", admission.FatherName ?? "", "Training Mode:", admission.TrainingMode ?? "");
                AddStudentRow("College:", admission.CollegeName ?? "", "Course:", admission.Course ?? "");
                AddStudentRow("Session:", admission.Session ?? "", "Training Batch:", admission.TrainingBatch ?? "");
                AddStudentRow("Gender:", admission.Gender ?? "", "Mobile No:", admission.StudentMobileNo ?? "");
                studentInfoTable.AddCell(new PdfPCell(new Phrase("Address:", boldFont))
                {
                    Border = Rectangle.NO_BORDER,
                    PaddingBottom = 6f
                });

                studentInfoTable.AddCell(new PdfPCell(new Phrase(admission.CorrespondanceAddress ?? "", normalFont))
                {
                    Border = Rectangle.NO_BORDER,   // ❌ underline removed
                    Colspan = 3,
                    PaddingBottom = 6f
                });

                doc.Add(studentInfoTable);
            }

            // === Installments Section ===
            if (installments != null && installments.Any())
            {
                doc.Add(new Paragraph("INSTALLMENT DETAILS", boldFont)
                {
                    SpacingBefore = 15f,
                    SpacingAfter = 8f
                });

                PdfPTable installmentTable = new PdfPTable(5);
                installmentTable.WidthPercentage = 100;
                installmentTable.SetWidths(new float[] { 25, 20, 20, 20, 15 });

                // Table headers
                string[] installmentHeaders = { "Installment Name", "Installment Amount", "Next Date", "Paid Amount", "Remaining" };
                foreach (var header in installmentHeaders)
                {
                    PdfPCell headerCell = new PdfPCell(new Phrase(header, boldFont))
                    {
                        BackgroundColor = new BaseColor(220, 220, 220),
                        HorizontalAlignment = Element.ALIGN_CENTER,
                        Padding = 5
                    };
                    installmentTable.AddCell(headerCell);
                }

                // Table rows
                foreach (var installment in installments)
                {
                    installmentTable.AddCell(new PdfPCell(new Phrase(installment.InstallmentName ?? "", normalFont)) { Padding = 4 });
                    installmentTable.AddCell(new PdfPCell(new Phrase(installment.InstallmentPaid ?? "0", normalFont))
                    {
                        HorizontalAlignment = Element.ALIGN_RIGHT,
                        Padding = 4
                    });

                    DateTime nextDate;
                    string dateStr = DateTime.TryParse(installment.NextDateInstallment, out nextDate) ?
                        nextDate.ToString("dd/MM/yyyy") : "";
                    installmentTable.AddCell(new PdfPCell(new Phrase(dateStr, normalFont)) { Padding = 4 });

                    installmentTable.AddCell(new PdfPCell(new Phrase(installment.PaidAmount ?? "0", normalFont))
                    {
                        HorizontalAlignment = Element.ALIGN_RIGHT,
                        Padding = 4
                    });

                    installmentTable.AddCell(new PdfPCell(new Phrase(installment.RemainingAmountInstallment ?? "0", normalFont))
                    {
                        HorizontalAlignment = Element.ALIGN_RIGHT,
                        Padding = 4
                    });
                }

                doc.Add(installmentTable);
            }

            // === Fee History Section ===
            //if (history != null && history.Any())
            //{
            //    doc.Add(new Paragraph("FEE HISTORY", boldFont)
            //    {
            //        SpacingBefore = 20f,
            //        SpacingAfter = 8f
            //    });

            //    PdfPTable historyTable = new PdfPTable(6);
            //    historyTable.WidthPercentage = 100;
            //    historyTable.SetWidths(new float[] { 15, 15, 35, 12, 12, 11 });

            //    // Table headers
            //    string[] historyHeaders = { "Date", "Receipt No", "Particulars", "Installment", "Debit", "Credit", "Balance" };
            //    foreach (var header in historyHeaders)
            //    {
            //        PdfPCell headerCell = new PdfPCell(new Phrase(header, boldFont))
            //        {
            //            BackgroundColor = new BaseColor(220, 220, 220),
            //            HorizontalAlignment = Element.ALIGN_CENTER,
            //            Padding = 5
            //        };
            //        historyTable.AddCell(headerCell);
            //    }

            //    // Calculate running balance
            //    decimal runningBalance = 0;
            //    var sortedHistory = history
            //        .OrderBy(l => l.ReceiptNo.HasValue && l.ReceiptNo > 0)
            //        .ThenBy(l => l.DateEntry)
            //        .ThenByDescending(l => (l.Debit ?? 0) > 0)
            //        .ToList();

            //    foreach (var item in sortedHistory)
            //    {
            //        decimal debit = item.Debit ?? 0;
            //        decimal credit = item.Credit ?? 0;
            //        runningBalance += (debit - credit);

            //        historyTable.AddCell(new PdfPCell(new Phrase(item.DateEntry?.ToString("dd/MM/yyyy") ?? "", normalFont)) { Padding = 4 });
            //        historyTable.AddCell(new PdfPCell(new Phrase(item.ReceiptNo?.ToString() ?? "", normalFont)) { Padding = 4 });
            //        historyTable.AddCell(new PdfPCell(new Phrase(item.Particulars ?? "", normalFont)) { Padding = 4 });
            //        historyTable.AddCell(new PdfPCell(new Phrase(item.InstallmentName ?? "", normalFont)) { Padding = 4 });
            //        historyTable.AddCell(new PdfPCell(new Phrase(debit.ToString("F0"), normalFont))
            //        {
            //            HorizontalAlignment = Element.ALIGN_RIGHT,
            //            Padding = 4
            //        });
            //        historyTable.AddCell(new PdfPCell(new Phrase(credit.ToString("F0"), normalFont))
            //        {
            //            HorizontalAlignment = Element.ALIGN_RIGHT,
            //            Padding = 4
            //        });
            //        historyTable.AddCell(new PdfPCell(new Phrase(runningBalance.ToString("F0"), normalFont))
            //        {
            //            HorizontalAlignment = Element.ALIGN_RIGHT,
            //            Padding = 4
            //        });
            //    }

            //    // Total row
            //    PdfPCell totalLabelCell = new PdfPCell(new Phrase("TOTAL", boldFont))
            //    {
            //        Colspan = 4,
            //        HorizontalAlignment = Element.ALIGN_CENTER,
            //        Padding = 5,
            //        BackgroundColor = new BaseColor(230, 230, 250)
            //    };
            //    historyTable.AddCell(totalLabelCell);

            //    historyTable.AddCell(new PdfPCell(new Phrase(totalDebit.ToString("F0"), boldFont))
            //    {
            //        HorizontalAlignment = Element.ALIGN_RIGHT,
            //        Padding = 5,
            //        BackgroundColor = new BaseColor(230, 230, 250)
            //    });

            //    historyTable.AddCell(new PdfPCell(new Phrase(totalCredit.ToString("F0"), boldFont))
            //    {
            //        HorizontalAlignment = Element.ALIGN_RIGHT,
            //        Padding = 5,
            //        BackgroundColor = new BaseColor(230, 230, 250)
            //    });

            //    historyTable.AddCell(new PdfPCell(new Phrase(balance.ToString("F0"), boldFont))
            //    {
            //        HorizontalAlignment = Element.ALIGN_RIGHT,
            //        Padding = 5,
            //        BackgroundColor = new BaseColor(230, 230, 250)
            //    });

            //    doc.Add(historyTable);
            //}

            // === Summary Section ===
            doc.Add(new Paragraph("\n"));

            PdfPTable summaryTable = new PdfPTable(3);
            summaryTable.WidthPercentage = 100;
            summaryTable.SetWidths(new float[] { 33, 33, 34 });

            PdfPCell summaryCell1 = new PdfPCell(new Phrase($"Total Debit: {totalDebit:F0}", boldFont))
            {
                BackgroundColor = new BaseColor(173, 216, 230), // Light blue
                HorizontalAlignment = Element.ALIGN_CENTER,
                Padding = 8
            };

            PdfPCell summaryCell2 = new PdfPCell(new Phrase($"Total Credit: {totalCredit:F0}", boldFont))
            {
                BackgroundColor = new BaseColor(144, 238, 144), // Light green
                HorizontalAlignment = Element.ALIGN_CENTER,
                Padding = 8
            };

            PdfPCell summaryCell3 = new PdfPCell(new Phrase($"Balance: {balance:F0}", boldFont))
            {
                BackgroundColor = new BaseColor(255, 228, 181), // Light orange
                HorizontalAlignment = Element.ALIGN_CENTER,
                Padding = 8
            };

            summaryTable.AddCell(summaryCell1);
            summaryTable.AddCell(summaryCell2);
            summaryTable.AddCell(summaryCell3);

            doc.Add(summaryTable);

            // === Footer ===
            doc.Add(new Paragraph("\n\n"));
            doc.Add(new Paragraph($"Report Generated On: {DateTime.Now.ToString("dd/MM/yyyy hh:mm tt")}", smallFont)
            {
                Alignment = Element.ALIGN_RIGHT
            });

            doc.Close();
            ms.Position = 0;
            return ms;
        }





        [HttpGet]
        public IActionResult CreditDebitFee(long? idNo)
        {
            var model = new LedgerAdmissionViewModel
            {
                Ledger = new Ledger
                {
                    IDNo = idNo ?? 0,   //  IDNo vapas set kar diya!
                    OnAccountOf = "Training Fee",
                    ModeOfPayment = "Cash",
                    ChequeDraftDate = DateTime.Today.ToString("yyyy-MM-dd")
                }
            };

            LoadInstallmentName();
            LoadBankNames();

            ViewBag.IsDayClosed = IsDayClosed();

            if (TempData["Saved"] != null && TempData["Saved"].ToString() == "true"
               && TempData["TransactionID"] != null)
            {
                ViewBag.ShowReport = true;
                ViewBag.TransactionID = TempData["TransactionID"].ToString();
            }
            else
            {
                ViewBag.ShowReport = false;
            }

            return View(model);
        }


        private bool IsDayClosed()
        {
            var indiaTime = TimeZoneInfo.ConvertTimeFromUtc(
                DateTime.UtcNow,
                TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")
            );

            return _context.DayClose.Any(x => x.Date == indiaTime.Date && x.IsClosed);
        }




        [HttpPost]
        public IActionResult CreditDebitFee(LedgerAdmissionViewModel input)
        {
            if (IsDayClosed())
            {
                TempData["ErrorMessage"] = "Day already closed. No receipts can be created.";
                return RedirectToAction("CreditDebitFee", new { idNo = input?.Ledger?.IDNo });
            }

            if (input == null || input.Ledger == null)
                return BadRequest();

            string userRole = HttpContext.Session.GetString("UserRole") ?? "";
            var userId = HttpContext.Session.GetString("UserID");
            if (input == null || input.Ledger == null)
                return BadRequest("Invalid input data.");

            bool atLeastOneSaved = false;

            // ====== EXISTING INSTALLMENT LOGIC ======
            if (input.Installments != null)
            {
                foreach (var installment in input.Installments)
                {
                    // Skip installments with no remaining amount
                    if (string.IsNullOrEmpty(installment.RemainingAmountInstallment) ||
                        installment.RemainingAmountInstallment == "0")
                    {
                        continue;
                    }

                    // Parse user input safely
                    bool isPaidValid = decimal.TryParse(installment.InstallmentPaid, out decimal installmentPaidValue);
                    bool isAmountValid = decimal.TryParse(installment.PaidAmount, out decimal paidAmountValue);

                    bool allFieldsFilled =
                        !string.IsNullOrWhiteSpace(installment.InstallmentName) &&
                        isPaidValid && installmentPaidValue > 0 &&
                        !string.IsNullOrWhiteSpace(installment.NextDateInstallment) &&
                        isAmountValid && paidAmountValue > 0;

                    if (!allFieldsFilled)
                        continue;

                    // --- Update existing ledger NextDateInstallment ---
                    var ledgerRows = _context.Ledger
                        .Where(l => l.IDNo == input.Ledger.IDNo &&
                                    !string.IsNullOrEmpty(l.InstallmentName))
                        .ToList()
                        .Where(l => l.InstallmentName.Split(',').Select(n => n.Trim())
                                    .Contains(installment.InstallmentName))
                        .ToList();

                    foreach (var row in ledgerRows)
                    {
                        var names = row.InstallmentName.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                        .Select(n => n.Trim()).ToList();

                        var dates = (row.NextDateInstallment ?? "")
                                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                                        .Select(d => d.Trim()).ToList();

                        for (int i = 0; i < names.Count; i++)
                        {
                            if (names[i] == installment.InstallmentName)
                            {
                                DateTime oldDate = DateTime.TryParse(dates.ElementAtOrDefault(i), out var od) ? od : DateTime.MinValue;
                                DateTime newDate = DateTime.TryParse(installment.NextDateInstallment, out var nd) ? nd : DateTime.MinValue;

                                if (newDate > oldDate)
                                {
                                    if (dates.Count > i)
                                        dates[i] = newDate.ToString("yyyy-MM-dd");
                                    else
                                        dates.Add(newDate.ToString("yyyy-MM-dd"));
                                }
                            }
                        }

                        row.NextDateInstallment = string.Join(",", dates);
                        _context.Ledger.Update(row);
                    }

                    // --- Calculate remaining amount ---
                    decimal remainingAmount = installmentPaidValue - paidAmountValue;

                    // --- Insert new ledger record for received payment ---
                    Ledger ledger = new Ledger
                    {
                        TransactionID = (_context.Ledger.Select(x => (long?)x.TransactionID).Max() ?? 1000) + 1,
                        IDNo = input.Ledger.IDNo,
                        Session = input.Admission.Session,
                        StudentName = input.Admission.StudentName,
                        CollegeName = input.Admission.CollegeName,
                        FatherName = input.Admission.FatherName,
                        MotherName = input.Admission.MotherName,
                        Course = input.Admission.Course,
                        Sex = input.Admission.Gender,
                        Semester = input.Admission.TrainingBatch,
                        UserID = userId,

                        OnAccountOf = input.Ledger.OnAccountOf,
                        Particulars = $"{input.Ledger.OnAccountOf} by Receipt No. {input.Ledger.ReceiptNo}",
                        //  DateEntry = DateTime.Now,
                        DateEntry = TimeZoneInfo.ConvertTimeFromUtc(
                            DateTime.UtcNow,
                            TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")
                        ),



                        ReceiptType = "Single",
                        TransactionType = "Credit",
                        LedgerName = "Fee",
                        ReceiptNo = input.Ledger.ReceiptNo,
                        ModeOfPayment = input.Ledger.ModeOfPayment,
                        ChequeDraftNo = input.Ledger.ChequeDraftNo,
                        RefundAmount = input.Ledger.RefundAmount,
                        ChequeDraftBank = input.Ledger.ChequeDraftBank,
                        InstallmentName = installment.InstallmentName,
                        InstallmentPaid = installmentPaidValue.ToString(),
                        NextDateInstallment = installment.NextDateInstallment,
                        RemainingAmountInstallment = remainingAmount.ToString(),
                        Credit = isAmountValid ? (int?)paidAmountValue : null
                    };

                    if (!string.IsNullOrWhiteSpace(input.Ledger.ChequeDraftDate) &&
                        DateTime.TryParse(input.Ledger.ChequeDraftDate, out DateTime tempDate))
                    {
                        ledger.ChequeDraftDate = tempDate.ToString("yyyy-MM-dd");
                    }

                    _context.Ledger.Add(ledger);
                    atLeastOneSaved = true;
                }
            }

            // ====== NEW: Handle if NO installment ======
            if (!atLeastOneSaved)
            {
                // Parse credit amount safely
                // if (decimal.TryParse(Convert.ToString(input.Ledger.Credit), out decimal creditValue) && creditValue > 0)
                if (decimal.TryParse(Convert.ToString(input.Ledger.Credit), out decimal creditValue)&& creditValue != 0)
                {
                    Ledger ledger = new Ledger
                    {
                        TransactionID = (_context.Ledger.Select(x => (long?)x.TransactionID).Max() ?? 1000) + 1,
                        IDNo = input.Ledger.IDNo,
                        Session = input.Admission.Session,
                        StudentName = input.Admission.StudentName,
                        CollegeName = input.Admission.CollegeName,
                        FatherName = input.Admission.FatherName,
                        MotherName = input.Admission.MotherName,
                        Course = input.Admission.Course,
                        Sex = input.Admission.Gender,
                        Semester = input.Admission.TrainingBatch,
                        UserID = userId,
                        OnAccountOf = input.Ledger.OnAccountOf,
                        Particulars = $"{input.Ledger.OnAccountOf} by Receipt No. {input.Ledger.ReceiptNo}",
                        //DateEntry = DateTime.Now,
                        DateEntry = TimeZoneInfo.ConvertTimeFromUtc(
                            DateTime.UtcNow,
                            TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")
                        ),
                        ReceiptType = "Single",
                        TransactionType = "Credit",
                        LedgerName = "Fee",
                        ReceiptNo = input.Ledger.ReceiptNo,
                        ModeOfPayment = input.Ledger.ModeOfPayment,
                        ChequeDraftNo = input.Ledger.ChequeDraftNo,
                        RefundAmount=input.Ledger.RefundAmount,
                        ChequeDraftBank = input.Ledger.ChequeDraftBank,
                        Credit = (int)creditValue
                    };

                    if (!string.IsNullOrWhiteSpace(input.Ledger.ChequeDraftDate) &&
                        DateTime.TryParse(input.Ledger.ChequeDraftDate, out DateTime tempDate))
                    {
                        ledger.ChequeDraftDate = tempDate.ToString("yyyy-MM-dd");
                    }

                    _context.Ledger.Add(ledger);
                    atLeastOneSaved = true;
                }
            }

            // ====== SAVE CHANGES ======
            if (!atLeastOneSaved)
                return BadRequest("Please enter credit amount or installment details to save.");

            _context.SaveChanges();
            // return RedirectToAction("CreditDebitFee");
            return RedirectToAction("CreditDebitFee", new { idNo = input.Ledger.IDNo });

        }






        [HttpGet]
        public IActionResult Cancelreceipt()
        {
            LoadDropdowns();
            return View();
        }

[HttpPost]
    public IActionResult Cancelreceipt(string collegeName, string receiptNo)
    {
        if (string.IsNullOrWhiteSpace(collegeName) || string.IsNullOrWhiteSpace(receiptNo))
        {
            TempData["Error"] = "College Name AND Receipt No ARE REQUIRED";
            return View();
        }

        if (!int.TryParse(receiptNo, out int receiptNoInt))
        {
            TempData["Error"] = "WRONG Receipt No";
            return View();
        }

        var ledgerEntry = _context.Ledger
            .FirstOrDefault(x => x.CollegeName == collegeName && x.ReceiptNo == receiptNoInt);

        if (ledgerEntry == null)
        {
            TempData["Error"] = "NO RECORD FOUND FOR GIVEN College AND Receipt No";
            return View();
        }

        //  Safely parse date
        DateTime? chequeDate = null;
        if (DateTime.TryParse(ledgerEntry.ChequeDraftDate, out DateTime parsed))
            chequeDate = parsed;

        using var transaction = _context.Database.BeginTransaction();

        try
        {
            //  Direct SQL Insert into CancelledReceipt table
            _context.Database.ExecuteSqlRaw(@"
            INSERT INTO CancelledReceipt
            (CollegeName, DateEntry, IDNo, StudentName, FatherName, ReceiptNo, LedgerName, Particulars,
             ModeOfPayment, Debit, Credit, Balance, ChequeDraftDate, ChequeDraftNo, ChequeDraftBank,
             Session, UserID, Comments, Course)
            VALUES
            ({0}, {1}, {2}, {3}, {4}, {5}, {6}, {7},
             {8}, {9}, {10}, {11}, {12}, {13}, {14},
             {15}, {16}, {17}, {18})
        ",
            ledgerEntry.CollegeName,
            ledgerEntry.DateEntry,
            ledgerEntry.IDNo,
            ledgerEntry.StudentName,
            ledgerEntry.FatherName,
            ledgerEntry.ReceiptNo,
            ledgerEntry.LedgerName,
            ledgerEntry.Particulars,
            ledgerEntry.ModeOfPayment,
            ledgerEntry.Debit,
            ledgerEntry.Credit,
            ledgerEntry.Balance,
            chequeDate,
            ledgerEntry.ChequeDraftNo,
            ledgerEntry.ChequeDraftBank,
            ledgerEntry.Session,
            ledgerEntry.UserID,
            ledgerEntry.Comments,
            ledgerEntry.Course);

            //  Delete from Ledger
            _context.Ledger.Remove(ledgerEntry);
            _context.SaveChanges();

            //  Commit both operations together
            transaction.Commit();

            TempData["Success"] = "Receipt cancelled and moved to CancelledReceipt successfully.";
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            TempData["Error"] = "Error while cancelling receipt: " + ex.Message;
        }

        return RedirectToAction("Cancelreceipt");
    }

    private void LoadDropdowns()
        {
            ViewBag.Companies = _context.MasterCoursesnew
                .Select(c => c.Companies)
                .Distinct()
                .Select(name => new SelectListItem { Value = name, Text = name })
                .ToList();
        }

        [HttpPost]
        public async Task<IActionResult> FindByIDno(Ledger ledger)
        {
            if (ledger.IDNo == null || ledger.IDNo == 0)
            {
                ViewBag.Message = "Please enter ID No!";
                LoadBankNames();
                return View("CreditDebitFee", new LedgerAdmissionViewModel
                {
                    Ledger = new Ledger
                    {
                        IDNo = ledger.IDNo,
                        OnAccountOf = "Training Fee",
                        ModeOfPayment = "Cash",
                        ChequeDraftDate = DateTime.Today.ToString("yyyy-MM-dd")
                    }
                });
            }
            var ledgerEntries = await _context.Ledger
    .Where(l => l.IDNo == ledger.IDNo)
    .ToListAsync();

            // Sort: 1) ReceiptNo null or 0 first, 2) by DateEntry, 3) Debit rows before Credit
            ledgerEntries = ledgerEntries
                .OrderBy(l => l.ReceiptNo.HasValue && l.ReceiptNo > 0) // false comes first (null/0)
                .ThenBy(l => l.DateEntry)
                .ThenByDescending(l => (l.Debit ?? 0) > 0) // true (debit row) before false
                .ToList();


            //var ledgerEntries = await _context.Ledger
            //    .Where(l => l.IDNo == ledger.IDNo)
            //    .OrderBy(l => l.DateEntry)
            //    .ToListAsync();

            if (!ledgerEntries.Any())
            {
                ViewBag.Message = "No record found!";
                LoadBankNames(); LoadInstallmentName();
                return View("CreditDebitFee", new LedgerAdmissionViewModel
                {
                    Ledger = ledger
                });
            }

            var stream = GeneratePdfReport(ledgerEntries);
            Response.Headers.Add("Content-Disposition", "inline; filename=AccountStatusReport.pdf");
            return File(stream.ToArray(), "application/pdf");

        }

        [HttpPost]
        public async Task<IActionResult> FindByIDnoforAdmit(Ledger ledger)
        {
            if (ledger.IDNo == null || ledger.IDNo == 0)
            {
                ViewBag.Message = "Please enter ID No!";
                LoadBankNames(); LoadInstallmentName();
                return View("CreditDebitFee", new LedgerAdmissionViewModel
                {
                    Ledger = new Ledger
                    {
                        IDNo = ledger.IDNo,
                        OnAccountOf = "Training Fee",
                        ModeOfPayment = "Cash",
                        ChequeDraftDate = DateTime.Today.ToString("yyyy-MM-dd")
                    }
                });
            }
            var ledgerEntries = await _context.Ledger
    .Where(l => l.IDNo == ledger.IDNo)
    .ToListAsync();
            var admission = await _context.Admissions.FirstOrDefaultAsync(a => a.IDNo == ledger.IDNo);
   
            ledgerEntries = ledgerEntries
                .OrderBy(l => l.ReceiptNo.HasValue && l.ReceiptNo > 0) // false comes first (null/0)
                .ThenBy(l => l.DateEntry)
                .ThenByDescending(l => (l.Debit ?? 0) > 0) // true (debit row) before false
                .ToList();

            if (!ledgerEntries.Any())
            {
                ViewBag.Message = "No record found!";
                LoadBankNames(); LoadInstallmentName();
                return View("CreditDebitFee", new LedgerAdmissionViewModel
                {
                    Ledger = ledger
                });
            }

            var stream = GenerateAdmit(ledgerEntries);
            //var stream = GenerateAdmit(ledgerEntries, installmentComment);
            Response.Headers.Add("Content-Disposition", "inline; filename=AccountStatusReport.pdf");
            return File(stream.ToArray(), "application/pdf");

        }

        private MemoryStream GenerateAdmit(List<Ledger> ledgers)
        {
            var ms = new MemoryStream();
            Document doc = new Document(PageSize.A4, 40, 40, 40, 40);
            PdfWriter.GetInstance(doc, ms).CloseStream = false;
            doc.Open();

            var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
            var subTitleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);
            var normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);
            var boldFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);

            var first = ledgers.FirstOrDefault();
            if (first == null) return ms;

            // === Load Admission & Student Image ===
            // === Load Admission & Student Image ===
            var admission = _context.Admissions.FirstOrDefault(a => a.IDNo == first.IDNo);
            iTextSharp.text.Image? studentImage = null;

            try
            {
                if (admission?.Image != null && admission.Image.Length > 0)
                {
                    string imgValue = System.Text.Encoding.UTF8.GetString(admission.Image).Trim();

                    // ================= CASE 1: FULL URL =================
                    if (imgValue.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                    {
                        using (var client = new WebClient())
                        {
                            byte[] imgBytes = client.DownloadData(imgValue);
                            studentImage = iTextSharp.text.Image.GetInstance(imgBytes);
                            studentImage.ScaleToFit(100f, 100f);
                        }
                    }
                    // ================= CASE 2: LOCAL PATH (/images/...) =================
                    else if (imgValue.StartsWith("/images/", StringComparison.OrdinalIgnoreCase))
                    {
                        string localPath = Path.Combine(
                            Directory.GetCurrentDirectory(),
                            "wwwroot",
                            imgValue.TrimStart('/')
                        );

                        if (System.IO.File.Exists(localPath))
                        {
                            studentImage = iTextSharp.text.Image.GetInstance(localPath);
                            studentImage.ScaleToFit(100f, 100f);
                        }
                    }
                    // ================= CASE 3: OLD BINARY IMAGE =================
                    else
                    {
                        using (var msImg = new MemoryStream(admission.Image))
                        {
                            studentImage = iTextSharp.text.Image.GetInstance(msImg);
                            studentImage.ScaleToFit(100f, 100f);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Student image load error: " + ex.Message);
            }


            // ==== Date at top left ====
            Paragraph datePara = new Paragraph("Date: " + DateTime.Now.ToString("dd/MM/yyyy"), normalFont)
            {
                Alignment = Element.ALIGN_LEFT,
                SpacingAfter = 0f
            };
            doc.Add(datePara);

            // ==== Table with logo, title, student image ====
            PdfPTable topTable = new PdfPTable(3);
            topTable.WidthPercentage = 100;
            //topTable.SetWidths(new float[] { 25, 50, 25 });
            topTable.SetWidths(new float[] { 25, 60, 15 });

            // Company Logo
            PdfPCell logoCell;
            string logoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "image.jpg");
            if (System.IO.File.Exists(logoPath))
            {
                var logo = iTextSharp.text.Image.GetInstance(logoPath);
                logo.ScaleToFit(100f, 100f);
                logoCell = new PdfPCell(logo)
                {
                    Border = Rectangle.NO_BORDER,
                    HorizontalAlignment = Element.ALIGN_LEFT,
                    VerticalAlignment = Element.ALIGN_TOP
                };
            }
            else
            {
                logoCell = new PdfPCell(new Phrase("")) { Border = Rectangle.NO_BORDER };
            }
            topTable.AddCell(logoCell);

            // Title
            PdfPCell titleCell = new PdfPCell(new Phrase("ThinkNEXT Systems Private Limited", titleFont))
            {
                Border = Rectangle.NO_BORDER,
                HorizontalAlignment = Element.ALIGN_CENTER,
                VerticalAlignment = Element.ALIGN_MIDDLE,
                PaddingBottom = 20f
            };
            topTable.AddCell(titleCell);

            // Student Image Cell
            PdfPCell imageCell;
            if (studentImage != null)
            {
                imageCell = new PdfPCell(studentImage)
                {
                    Border = Rectangle.NO_BORDER,
                    HorizontalAlignment = Element.ALIGN_RIGHT,
                    VerticalAlignment = Element.ALIGN_TOP
                };
            }
            else
            {
                imageCell = new PdfPCell(new Phrase("")) { Border = Rectangle.NO_BORDER };
            }
            topTable.AddCell(imageCell);
            doc.Add(topTable);

            // ==== Admit Card Heading ====
            Paragraph admitCardPara = new Paragraph("ADMIT CARD", subTitleFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingBefore = -20f,
                SpacingAfter = 5f
            };
            doc.Add(admitCardPara);

            // ==== Info Table ====
            PdfPTable infoTable = new PdfPTable(2);
            infoTable.WidthPercentage = 100;
            infoTable.SpacingBefore = 2f;
            infoTable.SpacingAfter = 5f;
            infoTable.DefaultCell.Border = Rectangle.NO_BORDER;
            infoTable.SetWidths(new float[] { 30, 70 });

            void AddInfoRow(string label, string value)
            {
                var labelCell = new PdfPCell(new Phrase(label, boldFont))
                {
                    Border = Rectangle.NO_BORDER,
                    PaddingBottom = 6f
                };
                var valueCell = new PdfPCell(new Phrase(value, normalFont))
                {
                    Border = Rectangle.BOTTOM_BORDER,
                    PaddingBottom = 6f
                };
                infoTable.AddCell(labelCell);
                infoTable.AddCell(valueCell);
            }

            AddInfoRow("NAME OF THE STUDENT   :", first.StudentName ?? "");
            AddInfoRow("COURSE                              :", first.Course ?? "");
            AddInfoRow("DURATION OF COURSE    :", first.Semester ?? "");
            AddInfoRow("ID/REGISTRATION No        :", first.IDNo?.ToString() ?? "");

            int totalDebit = ledgers.Sum(x => x.Debit ?? 0);
            int totalCredit = ledgers.Sum(x => x.Credit ?? 0);
            int balance = totalDebit - totalCredit;
            AddInfoRow("BALANCE                            :", balance.ToString());

            doc.Add(infoTable);

            // ==== Signature Box ====
            PdfPTable signatureTable = new PdfPTable(1);
            signatureTable.WidthPercentage = 25;
            signatureTable.HorizontalAlignment = Element.ALIGN_RIGHT;
            signatureTable.SpacingBefore = 10f;

            PdfPCell rectBox = new PdfPCell(new Phrase(" "))
            {
                FixedHeight = 20f,
                Border = Rectangle.BOX,
                BorderWidth = 1f
            };
            signatureTable.AddCell(rectBox);

            PdfPCell signLabelCell = new PdfPCell(new Phrase("Signature", normalFont))
            {
                Border = Rectangle.NO_BORDER,
                HorizontalAlignment = Element.ALIGN_CENTER,
                PaddingTop = 3f
            };
            signatureTable.AddCell(signLabelCell);
            doc.Add(signatureTable);

            doc.Close();
            ms.Position = 0;
            return ms;
        }

        private MemoryStream GeneratePdfReport(List<Ledger> ledgers)
        {
            var ms = new MemoryStream();
            Document doc = new Document(PageSize.A4, 40, 40, 40, 40);
            PdfWriter.GetInstance(doc, ms).CloseStream = false;
            doc.Open();

            var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
            var subTitleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);
            var normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);
            var boldFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);

            var first = ledgers.FirstOrDefault();
            if (first == null) return ms;

            Paragraph time = new Paragraph(DateTime.Now.ToString("hh:mm tt"), normalFont)
            {
                Alignment = Element.ALIGN_RIGHT
            };
            doc.Add(time);

            PdfPTable headerTable = new PdfPTable(2);
            headerTable.WidthPercentage = 100;
            headerTable.SetWidths(new float[] { 20, 80 });

            iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance("wwwroot/images/ThinkNEXT Systems Pvt. Ltd..jpg");
            logo.ScaleAbsolute(130f, 130f);

            PdfPCell logoCell = new PdfPCell(logo)
            {
                Border = Rectangle.NO_BORDER,
                HorizontalAlignment = Element.ALIGN_LEFT,
                VerticalAlignment = Element.ALIGN_MIDDLE,
                PaddingBottom = 5
            };
            headerTable.AddCell(logoCell);

            PdfPCell titleCell = new PdfPCell();
            titleCell.Border = Rectangle.NO_BORDER;
            titleCell.HorizontalAlignment = Element.ALIGN_CENTER;
            titleCell.VerticalAlignment = Element.ALIGN_MIDDLE;

            Paragraph titlePara = new Paragraph("ThinkNEXT System Private Limited", titleFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 2
            };
            titleCell.AddElement(titlePara);

            Paragraph addressPara = new Paragraph("S.C.F. 113, TF, Sector-65, Phase-11, Mohali (Chandigarh)", normalFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 5
            };
            titleCell.AddElement(addressPara);

            headerTable.AddCell(titleCell);
            doc.Add(headerTable);

            doc.Add(new Paragraph("ACCOUNT STATUS REPORT", subTitleFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 10
            });

            PdfPTable dateIdTable = new PdfPTable(2);
            dateIdTable.WidthPercentage = 100;
            dateIdTable.SetWidths(new float[] { 50, 50 });

            dateIdTable.AddCell(new PdfPCell(new Phrase("Date: " + DateTime.Now.ToString("dd/MM/yyyy"), normalFont))
            {
                Border = Rectangle.NO_BORDER,
                HorizontalAlignment = Element.ALIGN_LEFT
            });
            dateIdTable.AddCell(new PdfPCell(new Phrase("ID No: " + first.IDNo, normalFont))
            {
                Border = Rectangle.NO_BORDER,
                HorizontalAlignment = Element.ALIGN_RIGHT
            });
            doc.Add(dateIdTable);
            doc.Add(new Paragraph("\n"));

            PdfPTable infoTable = new PdfPTable(4);
            infoTable.WidthPercentage = 100;
            infoTable.SetWidths(new float[] { 15, 35, 15, 35 });

            void AddFormRow(string label1, string value1, string label2, string value2)
            {
                infoTable.AddCell(new PdfPCell(new Phrase(label1, boldFont)) { Border = Rectangle.NO_BORDER });
                infoTable.AddCell(new PdfPCell(new Phrase(value1, normalFont)) { Border = Rectangle.BOTTOM_BORDER });
                infoTable.AddCell(new PdfPCell(new Phrase(label2, boldFont)) { Border = Rectangle.NO_BORDER });
                infoTable.AddCell(new PdfPCell(new Phrase(value2, normalFont)) { Border = Rectangle.BOTTOM_BORDER });
            }

            AddFormRow("Session:", first.Session ?? "", "Course:", first.Course ?? "");
            AddFormRow("Name:", first.StudentName ?? "", "Father Name:", first.FatherName ?? "");

            doc.Add(infoTable);
            doc.Add(new Paragraph("\n"));

            PdfPTable table = new PdfPTable(6);
            table.WidthPercentage = 100;
            table.SetWidths(new float[] { 16, 16, 30, 12, 12, 14 });

            string[] headers = { "Date Entry", "Receipt No", "Particulars", "Debit", "Credit", "Balance" };
            foreach (var h in headers)
            {
                PdfPCell header = new PdfPCell(new Phrase(h, boldFont))
                {
                    BackgroundColor = new BaseColor(220, 220, 220),
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Padding = 5
                };
                table.AddCell(header);
            }

            int totalDebit = 0, totalCredit = 0, balance = 0;

            foreach (var item in ledgers)
            {
                int debit = item.Debit ?? 0;
                int credit = item.Credit ?? 0;
                totalDebit += debit;
                totalCredit += credit;
                balance += debit - credit;

                table.AddCell(new PdfPCell(new Phrase(item.DateEntry?.ToString("dd/MM/yyyy") ?? "", normalFont)));
                table.AddCell(new PdfPCell(new Phrase(item.ReceiptNo?.ToString() ?? "", normalFont)));
                table.AddCell(new PdfPCell(new Phrase(item.Particulars ?? "", normalFont)));
                table.AddCell(new PdfPCell(new Phrase(debit.ToString(), normalFont)) { HorizontalAlignment = Element.ALIGN_RIGHT });
                table.AddCell(new PdfPCell(new Phrase(credit.ToString(), normalFont)) { HorizontalAlignment = Element.ALIGN_RIGHT });
                table.AddCell(new PdfPCell(new Phrase(balance.ToString(), normalFont)) { HorizontalAlignment = Element.ALIGN_RIGHT });
            }

            //  Total Row - spans 3 columns for "Total" text
            PdfPCell totalLabelCell = new PdfPCell(new Phrase("Total", boldFont))
            {
                Colspan = 3,
                HorizontalAlignment = Element.ALIGN_CENTER,
                PaddingTop = 5,
                PaddingBottom = 5,
                BackgroundColor = new BaseColor(230, 230, 250)
            };
            table.AddCell(totalLabelCell);

            PdfPCell totalDebitCell = new PdfPCell(new Phrase(totalDebit.ToString(), boldFont))
            {
                HorizontalAlignment = Element.ALIGN_CENTER,
                PaddingTop = 5,
                PaddingBottom = 5,
                BackgroundColor = new BaseColor(230, 230, 250)
            };
            table.AddCell(totalDebitCell);

            PdfPCell totalCreditCell = new PdfPCell(new Phrase(totalCredit.ToString(), boldFont))
            {
                HorizontalAlignment = Element.ALIGN_CENTER,
                PaddingTop = 5,
                PaddingBottom = 5,
                BackgroundColor = new BaseColor(230, 230, 250)
            };
            table.AddCell(totalCreditCell);

            PdfPCell totalBalanceCell = new PdfPCell(new Phrase(balance.ToString(), boldFont))
            {
                HorizontalAlignment = Element.ALIGN_CENTER,
                PaddingTop = 5,
                PaddingBottom = 5,
                BackgroundColor = new BaseColor(230, 230, 250)
            };
            table.AddCell(totalBalanceCell);

            doc.Add(table);
            doc.Close();
            ms.Position = 0;

            return ms;
        }

        private void LoadBankNames()
        {
            var bankList = _context.MasterBank
                .Select(c => c.BankName)
                .Distinct()
                .ToList();

            var selectList = bankList
                .Select(bankName => new SelectListItem
                {
                    Value = bankName,
                    Text = bankName
                })
                .ToList();

            // Insert the default "Select Bank Name" option at the top
            selectList.Insert(0, new SelectListItem
            {
                Value = "",
                Text = "Select Bank Name"
            });

            ViewBag.banknameall = selectList;
        }

        public IActionResult SearchByDate(DateTime? StartDate, DateTime? EndDate)
        {
            ViewBag.StartDate = StartDate;
            ViewBag.EndDate = EndDate;
            var ledgerQuery = _context.Ledger.AsQueryable();

            if (StartDate.HasValue)
                ledgerQuery = ledgerQuery.Where(x => x.DateEntry.HasValue && x.DateEntry.Value.Date >= StartDate.Value.Date);

            if (EndDate.HasValue)
                ledgerQuery = ledgerQuery.Where(x => x.DateEntry.HasValue && x.DateEntry.Value.Date <= EndDate.Value.Date);

            var history = ledgerQuery
                .OrderByDescending(x => x.DateEntry)
                .Select(x => new LedgerSummaryDto
                {
                    DateEntry = x.DateEntry,
                    IDNo = x.IDNo,
                    TransactionID = x.TransactionID,
                    // OnAccountOf = x.OnAccountOf,
                    ReceiptNo = x.ReceiptNo,
                    Debit = x.Debit,
                    ChequeDraftBank = x.ChequeDraftBank,
                    Credit = x.Credit,
                    ModeOfPayment = x.ModeOfPayment,
                    StudentName = x.StudentName,
                    Course = x.Course,
                    LedgerName = x.LedgerName,
                    ChequeDraftNo = x.ChequeDraftNo,
                    ChequeDraftDate = x.ChequeDraftDate,
                    Semester = x.Semester,
                    Session = x.Session,
                    FatherName = x.FatherName
                })
                .ToList();

            // Totals
            var totalDebit = history.Sum(x => x.Debit ?? 0);
            var totalCredit = history.Sum(x => x.Credit ?? 0);
            var totalCash = history.Where(x => x.ModeOfPayment == "Cash").Sum(x => x.Credit ?? 0);
            var totalBank = history.Where(x => x.ModeOfPayment == "Bank Transfer").Sum(x => x.Credit ?? 0);
            var transactionCount = history
         .Where(x => (x.Credit ?? 0) > 0 && !string.IsNullOrWhiteSpace(x.ModeOfPayment))
         .Count();

            LoadBankNames(); LoadInstallmentName();

            var model = new LedgerAdmissionViewModel
            {
                FeeHistorydate = history,
                TotalDebit = totalDebit,
                TotalCredit = totalCredit,
                TotalCash = totalCash,
                TotalBank = totalBank,

                TransactionCount = transactionCount
            };

            return View("CreditDebitFee", model);
        }

        public IActionResult Print(DateTime? StartDate, DateTime? EndDate)
        {
            ViewBag.StartDate = StartDate;
            ViewBag.EndDate = EndDate;
            var ledgerQuery = _context.Ledger.AsQueryable();

            if (StartDate.HasValue)
                ledgerQuery = ledgerQuery.Where(x => x.DateEntry.HasValue && x.DateEntry.Value.Date >= StartDate.Value.Date);

            if (EndDate.HasValue)
                ledgerQuery = ledgerQuery.Where(x => x.DateEntry.HasValue && x.DateEntry.Value.Date <= EndDate.Value.Date);

            var history = ledgerQuery
                .OrderByDescending(x => x.DateEntry)
                .Select(x => new LedgerSummaryDto
                {
                    DateEntry = x.DateEntry,
                    IDNo = x.IDNo,
                    TransactionID = x.TransactionID,
                    // OnAccountOf = x.OnAccountOf,
                    ReceiptNo = x.ReceiptNo,
                    Debit = x.Debit,
                    ChequeDraftBank = x.ChequeDraftBank,
                    Credit = x.Credit,
                    ModeOfPayment = x.ModeOfPayment,
                    StudentName = x.StudentName,
                    Course = x.Course,
                    LedgerName = x.LedgerName,
                    ChequeDraftNo = x.ChequeDraftNo,
                    ChequeDraftDate = x.ChequeDraftDate,
                    Semester = x.Semester,
                    Session = x.Session,
                    FatherName = x.FatherName
                })
                .ToList();

            // Totals
            var totalDebit = history.Sum(x => x.Debit ?? 0);
            var totalCredit = history.Sum(x => x.Credit ?? 0);
            var totalCash = history.Where(x => x.ModeOfPayment == "Cash").Sum(x => x.Credit ?? 0);
            var totalBank = history.Where(x => x.ModeOfPayment == "Bank Transfer").Sum(x => x.Credit ?? 0);
            var transactionCount = history
         .Where(x => (x.Credit ?? 0) > 0 && !string.IsNullOrWhiteSpace(x.ModeOfPayment))
         .Count();

            LoadBankNames(); LoadInstallmentName();

            var model = new LedgerAdmissionViewModel
            {
                FeeHistorydate = history,
                TotalDebit = totalDebit,
                TotalCredit = totalCredit,
                TotalCash = totalCash,
                TotalBank = totalBank,

                TransactionCount = transactionCount
            };

            return View("CreditDebitFee", model);
        }

        [HttpPost]
        public IActionResult GeneratePdf(DateTime? StartDate, DateTime? EndDate)
        {
            var ledgerQuery = _context.Ledger.AsQueryable();

            if (StartDate.HasValue)
                ledgerQuery = ledgerQuery.Where(x => x.DateEntry.HasValue && x.DateEntry.Value.Date >= StartDate.Value.Date);

            if (EndDate.HasValue)
                ledgerQuery = ledgerQuery.Where(x => x.DateEntry.HasValue && x.DateEntry.Value.Date <= EndDate.Value.Date);

            var history = ledgerQuery
                .OrderByDescending(x => x.DateEntry)
                .ToList();

            // Create PDF
            using var stream = new MemoryStream();
            var document = new iTextSharp.text.Document();
            var writer = PdfWriter.GetInstance(document, stream);
            document.Open();

            // Header
            document.Add(new Paragraph("ThinkNEXT System Private Limited"));
            document.Add(new Paragraph("S.C.F. 113, TF, Sector-65, Phase-11, Mohali (Chandigarh)"));
            document.Add(new Paragraph(" "));

            // Table
            var table = new PdfPTable(7);
            table.AddCell("Date");
            table.AddCell("IDNo");
            table.AddCell("TransactionID");
            table.AddCell("Particulars");
            table.AddCell("ReceiptNo");
            table.AddCell("Debit");
            table.AddCell("Credit");

            decimal totalDebit = 0, totalCredit = 0;

            foreach (var item in history)
            {
                table.AddCell(item.DateEntry?.ToString("dd/MM/yyyy") ?? "");
                table.AddCell(item.DateEntry?.ToString("dd/MM/yyyy") ?? "");
                table.AddCell((item.IDNo ?? 0).ToString());
                table.AddCell(item.TransactionID.ToString());
                table.AddCell(item.OnAccountOf ?? "");
                table.AddCell((item.ReceiptNo ?? 0).ToString());
                table.AddCell((item.Debit ?? 0).ToString("F2"));
                table.AddCell((item.Credit ?? 0).ToString("F2"));

                totalDebit += item.Debit ?? 0;
                totalCredit += item.Credit ?? 0;
            }

            table.AddCell("");
            table.AddCell("");
            table.AddCell("");
            table.AddCell("");
            table.AddCell("Total");
            table.AddCell(totalDebit.ToString("F2"));
            table.AddCell(totalCredit.ToString("F2"));

            document.Add(table);
            document.Close();

            return File(stream.ToArray(), "application/pdf", "FeeHistory.pdf");
        }





    }
}
