using System;
using iTextSharp.text.pdf;
using iTextSharp.text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Asn1.X509;
using ThinknextSoft.Dbcontext;
using ThinknextSoft.Models;
using Org.BouncyCastle.Asn1.IsisMtt.X509;
using Org.BouncyCastle.Utilities.Collections;
using AspNetCore.Reporting;
using System.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authorization;

namespace ThinknextSoft.Controllers
{
    [DynamicAuthorize]
    public class AccountStatusController : Controller
    {
        private readonly AppDbcontext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AccountStatusController(AppDbcontext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;

            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
        }
        [HttpGet]
        public IActionResult Accountstatuspdf()
        {
            var model = new LedgerAdmissionViewModel
            {
                FeeHistorydate = new List<LedgerSummaryDto>()
            };
            return View(model);
        }
        //[HttpPost]
        //public IActionResult FindByIDno(Ledger ledger)
        //{
        //    // Validate input
        //    if (ledger == null || ledger.IDNo == null)
        //    {
        //        return BadRequest("IDNo is required.");
        //    }

        //    double idNoDouble = ledger.IDNo.Value;

        //    var ledgerList = _context.Ledger
        //        .Where(l => l.IDNo == idNoDouble)
        //        .ToList();

        //    if (!ledgerList.Any())
        //    {
        //        return NotFound("No data found for this IDNo.");
        //    }

        //    // Projection with safe parsing
        //    var data = ledgerList.Select(led =>
        //    {
        //        DateTime? chequeDate = null;
        //        if (!string.IsNullOrEmpty(led.ChequeDraftDate))
        //        {
        //            if (DateTime.TryParse(led.ChequeDraftDate, out DateTime dt))
        //                chequeDate = dt;
        //        }

        //        return new
        //        {
        //            IDNo = led.IDNo.ToString(),
        //            Name = led.StudentName ?? "",
        //            ReceiptNo = led.ReceiptNo.HasValue ? led.ReceiptNo.Value.ToString() : "",
        //            PaymentMode = led.ModeOfPayment ?? "",
        //            BankName = led.ChequeDraftBank ?? "",
        //            ChequeNo = led.ChequeDraftNo ?? "",
        //            ChequeDate = chequeDate,
        //            Amount = led.Credit ?? 0,
        //            Remarks = led.Remarks ?? "",
        //            Date = led.DateEntry ?? DateTime.MinValue
        //        };
        //    }).ToList();

        //    // रिपोर्ट का path
        //    var path = Path.Combine(_webHostEnvironment.WebRootPath, "Reports", "LedgerReport.rdlc");
        //    if (!System.IO.File.Exists(path))
        //    {
        //        return Content("Report file not found at path: " + path);
        //    }

        //    LocalReport report = new LocalReport(path);

        //    // DataTable बनाओ और डेटा भरो
        //    DataTable dt = new DataTable();
        //    dt.Columns.Add("IDNo", typeof(string));
        //    dt.Columns.Add("Name", typeof(string));
        //    dt.Columns.Add("ReceiptNo", typeof(string));
        //    dt.Columns.Add("PaymentMode", typeof(string));
        //    dt.Columns.Add("BankName", typeof(string));
        //    dt.Columns.Add("ChequeNo", typeof(string));
        //    dt.Columns.Add("ChequeDate", typeof(string));
        //    dt.Columns.Add("Amount", typeof(string));
        //    dt.Columns.Add("Remarks", typeof(string));
        //    dt.Columns.Add("Date", typeof(string));

        //    foreach (var item in data)
        //    {
        //        dt.Rows.Add(
        //            item.IDNo,
        //            item.Name,
        //            item.ReceiptNo,
        //            item.PaymentMode,
        //            item.BankName,
        //            item.ChequeNo,
        //            item.ChequeDate?.ToString("dd/MM/yyyy") ?? "",
        //            item.Amount.ToString(),
        //            item.Remarks,
        //            item.Date != DateTime.MinValue ? item.Date.ToString("dd/MM/yyyy") : ""
        //        );
        //    }

        //    report.AddDataSource("LedgerDataSet", dt);

        //    string mimetype = "";
        //    int extension = 1;

        //    var result = report.Execute(RenderType.Pdf, extension, null, mimetype);

        //    Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
        //    Response.Headers["Pragma"] = "no-cache";
        //    Response.Headers["Expires"] = "0";
        //    Response.Headers.Add("Content-Disposition", "inline; filename=LedgerReport.pdf");

        //    return File(result.MainStream, "application/pdf");
        //}



        //[HttpPost]
        //public async Task<IActionResult> FindByIDno(Ledger ledger)
        //{
        //    try
        //    {
        //        if (ledger.IDNo == null || ledger.IDNo == 0)
        //        {
        //            ViewBag.Message = "Please enter ID No!";
        //            return View("Accountstatuspdf");
        //        }

        //        var ledgerEntries = await _context.Ledger
        //            .Where(l => l.IDNo == ledger.IDNo)
        //            .OrderBy(l => l.DateEntry)
        //            .ToListAsync();

        //        if (ledgerEntries == null || ledgerEntries.Count == 0)
        //        {
        //            ViewBag.Message = "No record found!";
        //            return View("Accountstatuspdf");
        //        }

        //        string reportPath = Path.Combine(_webHostEnv.WebRootPath, "Reports", "LedgerReport.rdlc");

        //        if (!System.IO.File.Exists(reportPath))
        //        {
        //            ViewBag.Message = "Report file not found.";
        //            return View("Accountstatuspdf");
        //        }

        //        DataTable dt = new DataTable("LedgerDataSet");
        //        dt.Columns.Add("DateEntry");
        //        dt.Columns.Add("ReceiptNo");
        //        dt.Columns.Add("Particulars");
        //        dt.Columns.Add("Debit");
        //        dt.Columns.Add("Credit");
        //        dt.Columns.Add("Balance");

        //        int runningBalance = 0;
        //        int totalDebit = 0;
        //        int totalCredit = 0;

        //        foreach (var item in ledgerEntries)
        //        {
        //            int debit = item.Debit ?? 0;
        //            int credit = item.Credit ?? 0;
        //            runningBalance += debit - credit;
        //            totalDebit += debit;
        //            totalCredit += credit;

        //            dt.Rows.Add(
        //                item.DateEntry?.ToString("dd/MM/yyyy") ?? "",
        //                item.ReceiptNo?.ToString() ?? "",
        //                item.Particulars ?? "",
        //                debit.ToString(),
        //                credit.ToString(),
        //                runningBalance.ToString()
        //            );
        //        }

        //        var student = await _context.Admissions.FirstOrDefaultAsync(a => a.IDNo == ledger.IDNo);

        //        var parameters = new Dictionary<string, string>
        //{
        //    { "Name", student?.StudentName ?? "" },
        //    { "FatherName", student?.FatherName ?? "" },
        //    { "Course", student?.Course ?? "" },
        //    { "Session", student?.Session ?? "" },
        //    { "IDNo", student?.IDNo.ToString() ?? "" },
        //    { "TotalDebit", totalDebit.ToString() },
        //    { "TotalCredit", totalCredit.ToString() },
        //    { "TotalBalance", runningBalance.ToString() },
        //    { "CurrentDate", DateTime.Now.ToString("dd/MM/yyyy") },
        //    { "CurrentTime", DateTime.Now.ToString("hh:mm tt") }
        //};

        //        LocalReport report = new LocalReport(reportPath);

        //        report.AddDataSource("LedgerDataSet", dt);

        //        var result = report.Execute(RenderType.Pdf, 1, parameters);

        //        Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
        //        Response.Headers["Pragma"] = "no-cache";
        //        Response.Headers["Expires"] = "0";
        //        Response.Headers.Add("Content-Disposition", "inline; filename=LedgerReport.pdf");

        //        return File(result.MainStream, "application/pdf");
        //    }
        //    catch (Exception ex)
        //    {
        //        ViewBag.Message = "Error: " + ex.ToString(); 
        //        return View("Accountstatuspdf");
        //    }
        //}











        //[HttpPost]
        //public async Task<IActionResult> FindByIDno(Ledger ledger)
        //{
        //    if (ledger.IDNo == null || ledger.IDNo == 0)
        //    {
        //        ViewBag.Message = "Please enter ID No!";
        //        return View("Accountstatuspdf");
        //    }

        //    // Get ledger entries for this student
        //    var ledgerEntries = await _context.Ledger
        //        .Where(l => l.IDNo == ledger.IDNo)
        //        .OrderBy(l => l.DateEntry)
        //        .ToListAsync();

        //    if (!ledgerEntries.Any())
        //    {
        //        ViewBag.Message = "No record found!";
        //        return View("Accountstatuspdf");
        //    }

        //    // Prepare RDLC report
        //    string mimetype = "";
        //    int extension = 1;
        //    var path = Path.Combine(_webHostEnv.WebRootPath, "Reports", "LedgerReport.rdlc");
        //    LocalReport lr = new LocalReport(path);

        //    // Prepare DataTable for ledger entries
        //    DataTable dt = new DataTable("Ledger");
        //    dt.Columns.Add("DateEntry");
        //    dt.Columns.Add("ReceiptNo");
        //    dt.Columns.Add("Particulars");
        //    dt.Columns.Add("Debit");
        //    dt.Columns.Add("Credit");
        //    dt.Columns.Add("Balance");

        //    int runningBalance = 0;
        //    foreach (var item in ledgerEntries)
        //    {
        //        int debit = item.Debit ?? 0;
        //        int credit = item.Credit ?? 0;
        //        runningBalance += debit - credit;

        //        dt.Rows.Add(
        //            item.DateEntry?.ToString("dd/MM/yyyy") ?? "",
        //            item.ReceiptNo?.ToString() ?? "",
        //            item.Particulars ?? "",
        //            debit.ToString(),
        //            credit.ToString(),
        //            runningBalance.ToString()
        //        );
        //    }

        //    lr.AddDataSource("DataSet1", dt); // Must match DataSet name in RDLC

        //    // Get student info
        //    var student = await _context.Admissions
        //        .FirstOrDefaultAsync(a => a.IDNo == ledger.IDNo);

        //    var reportData = new Dictionary<string, string>
        //    {
        //        { "Name", student?.StudentName ?? "" },
        //        { "FatherName", student?.FatherName ?? "" },
        //        { "Course", student?.Course ?? "" },
        //        { "Session", student?.Session ?? "" },
        //        { "IDNo", student?.IDNo.ToString() ?? "" }
        //    };

        //    var result = lr.Execute(RenderType.Pdf, extension, reportData, mimetype);

        //    Response.Headers.Add("Content-Disposition", "inline; filename=AccountStatusReport.pdf");
        //    return File(result.MainStream, "application/pdf");
        //}








        [HttpPost]
        public async Task<IActionResult> FindByIDno(Ledger ledger)
        {
            if (ledger.IDNo == null || ledger.IDNo == 0)
            {
                ViewBag.Message = "Please enter ID No!";
                LoadBankNames();
                return View("Accountstatuspdf", new LedgerAdmissionViewModel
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


            if (!ledgerEntries.Any())
            {
                ViewBag.Message = "No record found!";
                LoadBankNames();
                return View("Accountstatuspdf", new LedgerAdmissionViewModel
                {
                    Ledger = ledger
                });
            }

            var stream = GeneratePdfReport(ledgerEntries);
            Response.Headers.Add("Content-Disposition", "inline; filename=AccountStatusReport.pdf");
            return File(stream.ToArray(), "application/pdf");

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

            //  LOGO (Moved Up)
            iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance("wwwroot/images/image.jpg");
            logo.ScaleAbsolute(130f, 130f);

            PdfPCell logoCell = new PdfPCell(logo)
            {
                Border = Rectangle.NO_BORDER,
                HorizontalAlignment = Element.ALIGN_LEFT,
                VerticalAlignment = Element.ALIGN_TOP,
                PaddingTop = -50f,        //  LOGO UP
                PaddingBottom = 0
            };
            headerTable.AddCell(logoCell);

            //  TITLE SECTION (Moved Up)
            PdfPCell titleCell = new PdfPCell();
            titleCell.Border = Rectangle.NO_BORDER;
            titleCell.HorizontalAlignment = Element.ALIGN_CENTER;
            titleCell.VerticalAlignment = Element.ALIGN_TOP;
            titleCell.PaddingTop = -10f;     //  TITLE UP

            Paragraph titlePara = new Paragraph("ThinkNEXT Systems Private Limited", titleFont)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 0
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
                SpacingBefore = -40f,   //  Heading Up
                SpacingAfter = 5        //  Reduce bottom space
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

            PdfPCell totalLabelCell = new PdfPCell(new Phrase("Total", boldFont))
            {
                Colspan = 3,
                HorizontalAlignment = Element.ALIGN_CENTER,
                PaddingTop = 5,
                PaddingBottom = 5,
                BackgroundColor = new BaseColor(230, 230, 250)
            };
            table.AddCell(totalLabelCell);

            table.AddCell(new PdfPCell(new Phrase(totalDebit.ToString(), boldFont)) { HorizontalAlignment = Element.ALIGN_CENTER });
            table.AddCell(new PdfPCell(new Phrase(totalCredit.ToString(), boldFont)) { HorizontalAlignment = Element.ALIGN_CENTER });
            table.AddCell(new PdfPCell(new Phrase(balance.ToString(), boldFont)) { HorizontalAlignment = Element.ALIGN_CENTER });

            doc.Add(table);
            doc.Close();
            ms.Position = 0;

            return ms;
        }


























        //private MemoryStream GeneratePdfReport(List<Ledger> ledgers)
        //{
        //    var ms = new MemoryStream();
        //    Document doc = new Document(PageSize.A4, 40, 40, 40, 40);
        //    PdfWriter.GetInstance(doc, ms).CloseStream = false;
        //    doc.Open();

        //    var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
        //    var subTitleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);
        //    var normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);
        //    var boldFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);

        //    var first = ledgers.FirstOrDefault();
        //    if (first == null) return ms;

        //    Paragraph time = new Paragraph(DateTime.Now.ToString("hh:mm tt"), normalFont)
        //    {
        //        Alignment = Element.ALIGN_RIGHT
        //    };
        //    doc.Add(time);

        //    PdfPTable headerTable = new PdfPTable(2);
        //    headerTable.WidthPercentage = 100;
        //    headerTable.SetWidths(new float[] { 20, 80 });

        //    iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance("wwwroot/images/ThinkNEXT Systems Pvt. Ltd..jpg");
        //    logo.ScaleAbsolute(130f, 130f);

        //    PdfPCell logoCell = new PdfPCell(logo)
        //    {
        //        Border = Rectangle.NO_BORDER,
        //        HorizontalAlignment = Element.ALIGN_LEFT,
        //        VerticalAlignment = Element.ALIGN_MIDDLE,
        //        PaddingBottom = 5
        //    };
        //    headerTable.AddCell(logoCell);

        //    PdfPCell titleCell = new PdfPCell();
        //    titleCell.Border = Rectangle.NO_BORDER;
        //    titleCell.HorizontalAlignment = Element.ALIGN_CENTER;
        //    titleCell.VerticalAlignment = Element.ALIGN_MIDDLE;

        //    Paragraph titlePara = new Paragraph("ThinkNEXT System Private Limited", titleFont)
        //    {
        //        Alignment = Element.ALIGN_CENTER,
        //        SpacingAfter = 2
        //    };
        //    titleCell.AddElement(titlePara);

        //    Paragraph addressPara = new Paragraph("S.C.F. 113, TF, Sector-65, Phase-11, Mohali (Chandigarh)", normalFont)
        //    {
        //        Alignment = Element.ALIGN_CENTER,
        //        SpacingAfter = 5
        //    };
        //    titleCell.AddElement(addressPara);

        //    headerTable.AddCell(titleCell);
        //    doc.Add(headerTable);

        //    doc.Add(new Paragraph("ACCOUNT STATUS REPORT", subTitleFont)
        //    {
        //        Alignment = Element.ALIGN_CENTER,
        //        SpacingAfter = 10
        //    });

        //    PdfPTable dateIdTable = new PdfPTable(2);
        //    dateIdTable.WidthPercentage = 100;
        //    dateIdTable.SetWidths(new float[] { 50, 50 });

        //    dateIdTable.AddCell(new PdfPCell(new Phrase("Date: " + DateTime.Now.ToString("dd/MM/yyyy"), normalFont))
        //    {
        //        Border = Rectangle.NO_BORDER,
        //        HorizontalAlignment = Element.ALIGN_LEFT
        //    });
        //    dateIdTable.AddCell(new PdfPCell(new Phrase("ID No: " + first.IDNo, normalFont))
        //    {
        //        Border = Rectangle.NO_BORDER,
        //        HorizontalAlignment = Element.ALIGN_RIGHT
        //    });
        //    doc.Add(dateIdTable);
        //    doc.Add(new Paragraph("\n"));

        //    PdfPTable infoTable = new PdfPTable(4);
        //    infoTable.WidthPercentage = 100;
        //    infoTable.SetWidths(new float[] { 15, 35, 15, 35 });

        //    void AddFormRow(string label1, string value1, string label2, string value2)
        //    {
        //        infoTable.AddCell(new PdfPCell(new Phrase(label1, boldFont)) { Border = Rectangle.NO_BORDER });
        //        infoTable.AddCell(new PdfPCell(new Phrase(value1, normalFont)) { Border = Rectangle.BOTTOM_BORDER });
        //        infoTable.AddCell(new PdfPCell(new Phrase(label2, boldFont)) { Border = Rectangle.NO_BORDER });
        //        infoTable.AddCell(new PdfPCell(new Phrase(value2, normalFont)) { Border = Rectangle.BOTTOM_BORDER });
        //    }

        //    AddFormRow("Session:", first.Session ?? "", "Course:", first.Course ?? "");
        //    AddFormRow("Name:", first.StudentName ?? "", "Father Name:", first.FatherName ?? "");

        //    doc.Add(infoTable);
        //    doc.Add(new Paragraph("\n"));

        //    PdfPTable table = new PdfPTable(6);
        //    table.WidthPercentage = 100;
        //    table.SetWidths(new float[] { 16, 16, 30, 12, 12, 14 });

        //    string[] headers = { "Date Entry", "Receipt No", "Particulars", "Debit", "Credit", "Balance" };
        //    foreach (var h in headers)
        //    {
        //        PdfPCell header = new PdfPCell(new Phrase(h, boldFont))
        //        {
        //            BackgroundColor = new BaseColor(220, 220, 220),
        //            HorizontalAlignment = Element.ALIGN_CENTER,
        //            Padding = 5
        //        };
        //        table.AddCell(header);
        //    }

        //    int totalDebit = 0, totalCredit = 0, balance = 0;

        //    foreach (var item in ledgers)
        //    {
        //        int debit = item.Debit ?? 0;
        //        int credit = item.Credit ?? 0;
        //        totalDebit += debit;
        //        totalCredit += credit;
        //        balance += debit - credit;

        //        table.AddCell(new PdfPCell(new Phrase(item.DateEntry?.ToString("dd/MM/yyyy") ?? "", normalFont)));
        //        table.AddCell(new PdfPCell(new Phrase(item.ReceiptNo?.ToString() ?? "", normalFont)));
        //        table.AddCell(new PdfPCell(new Phrase(item.Particulars ?? "", normalFont)));
        //        table.AddCell(new PdfPCell(new Phrase(debit.ToString(), normalFont)) { HorizontalAlignment = Element.ALIGN_RIGHT });
        //        table.AddCell(new PdfPCell(new Phrase(credit.ToString(), normalFont)) { HorizontalAlignment = Element.ALIGN_RIGHT });
        //        table.AddCell(new PdfPCell(new Phrase(balance.ToString(), normalFont)) { HorizontalAlignment = Element.ALIGN_RIGHT });
        //    }

        //    //  Total Row - spans 3 columns for "Total" text
        //    PdfPCell totalLabelCell = new PdfPCell(new Phrase("Total", boldFont))
        //    {
        //        Colspan = 3,
        //        HorizontalAlignment = Element.ALIGN_CENTER,
        //        PaddingTop = 5,
        //        PaddingBottom = 5,
        //        BackgroundColor = new BaseColor(230, 230, 250)
        //    };
        //    table.AddCell(totalLabelCell);

        //    PdfPCell totalDebitCell = new PdfPCell(new Phrase(totalDebit.ToString(), boldFont))
        //    {
        //        HorizontalAlignment = Element.ALIGN_CENTER,
        //        PaddingTop = 5,
        //        PaddingBottom = 5,
        //        BackgroundColor = new BaseColor(230, 230, 250)
        //    };
        //    table.AddCell(totalDebitCell);

        //    PdfPCell totalCreditCell = new PdfPCell(new Phrase(totalCredit.ToString(), boldFont))
        //    {
        //        HorizontalAlignment = Element.ALIGN_CENTER,
        //        PaddingTop = 5,
        //        PaddingBottom = 5,
        //        BackgroundColor = new BaseColor(230, 230, 250)
        //    };
        //    table.AddCell(totalCreditCell);

        //    PdfPCell totalBalanceCell = new PdfPCell(new Phrase(balance.ToString(), boldFont))
        //    {
        //        HorizontalAlignment = Element.ALIGN_CENTER,
        //        PaddingTop = 5,
        //        PaddingBottom = 5,
        //        BackgroundColor = new BaseColor(230, 230, 250)
        //    };
        //    table.AddCell(totalBalanceCell);

        //    doc.Add(table);
        //    doc.Close();
        //    ms.Position = 0;

        //    return ms;
        //}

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

        [HttpPost]

        public async Task<IActionResult> Find(Ledger ledger)
        {
            double id = ledger.IDNo ?? 0;

            if (ledger.IDNo == null || ledger.IDNo == 0)
            {
                ViewBag.Message = "Please enter ID No!";
                LoadBankNames();
                return View("Accountstatuspdf", new LedgerAdmissionViewModel
                {
                    Ledger = new Ledger
                    {
                        IDNo = ledger.IDNo,
                        OnAccountOf = "Training Fee",
                        ModeOfPayment = "Cash",
                        ChequeDraftDate = DateTime.Today.ToString("yyyy-MM-dd"),
                        Sex = ledger.Sex
                    }
                });
            }
            var admission = _context.Admissions.FirstOrDefault(x => x.IDNo == id);
            var history = _context.Ledger
                .Where(x => x.IDNo.HasValue && x.IDNo.Value == id)
                .OrderByDescending(x => x.DateEntry)
                .ToList();
            var ledgerEntries = await _context.Ledger
    .Where(l => l.IDNo == ledger.IDNo)
    .ToListAsync();

            // Sort: 1) ReceiptNo null or 0 first, 2) by DateEntry, 3) Debit rows before Credit
            ledgerEntries = ledgerEntries
                .OrderBy(l => l.ReceiptNo.HasValue && l.ReceiptNo > 0) // false comes first (null/0)
                .ThenBy(l => l.DateEntry)
                .ThenByDescending(l => (l.Debit ?? 0) > 0) // true (debit row) before false
                .ToList();


            if (!ledgerEntries.Any())
            {
                ViewBag.Message = "No record found!";
                LoadBankNames();
                return View("Accountstatuspdf", new LedgerAdmissionViewModel
                {
                    Ledger = ledger
                });
            }
            var model = new LedgerAdmissionViewModel
            {
                Ledger = ledger ?? new Ledger(),
                Admission = admission ?? new Admission(),
                FeeHistory = history
            };
            return View("Accountstatuspdf", model);
        }
    }
}