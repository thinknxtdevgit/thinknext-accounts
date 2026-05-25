using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Data;
using ThinknextSoft.Dbcontext;
using ThinknextSoft.Models;
using ThinknextSoft.Services;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Newtonsoft.Json;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.Globalization;
namespace ThinknextSoft.Controllers
{
    [Authorize]
    public class MultipleController : Controller
    {
        private readonly AppDbcontext _context;
        private readonly string _bgietConnection; private readonly BgietDbcontext _bgietContext;
    
        public MultipleController(AppDbcontext context, IConfiguration configuration, BgietDbcontext bgietContext)
        {
            _context = context;
            _bgietContext = bgietContext;

            _bgietConnection = configuration.GetConnectionString("bgietconnection");
        }


        //[HttpPost]
        //public async Task<IActionResult> btnSave(LedgerAdmissionViewModel model)
        //{
        //[HttpPost]
        //public async Task<IActionResult> btnSave(LedgerAdmissionViewModel model, string FeeDataJson)
        //{
        //    if (!string.IsNullOrEmpty(FeeDataJson))
        //        model.FeeHeadDto = JsonConvert.DeserializeObject<List<FeeHeadDto>>(FeeDataJson);

        //    if (model.Ledger == null || model.Ledger.IDNo == 0)
        //        return BadRequest("Invalid student or ledger data.");

        //    string varUserName = User.Identity.Name ?? HttpContext.Session.GetString("UserID") ?? "Unknown";

        //    // 1️⃣ Generate ReceiptNo
        //    model.Ledger.ReceiptNo = await CalcReceiptNo(
        //        model.Admission.CollegeName,
        //        "Fee",
        //        model.Admission.Session
        //    );

        //    model.Ledger.OnAccountOf ??= "Training Fee";
        //    model.Ledger.ModeOfPayment ??= "Cash";
        //    model.Ledger.DateEntry ??= DateTime.Today;

        //    // Validate IDNo
        //    await using var con = new SqlConnection(_bgietConnection);
        //    await con.OpenAsync();

        //    string sqlCheck = @"SELECT IDNo FROM Admissions WHERE IDNo=@IDNo";
        //    await using var cmdCheck = new SqlCommand(sqlCheck, con);
        //    cmdCheck.Parameters.AddWithValue("@IDNo", model.Ledger.IDNo);
        //    var idCheck = await cmdCheck.ExecuteScalarAsync();
        //    if (idCheck == null)
        //        return BadRequest("Invalid ID No.");

        //    // Get CollegeType and SemesterID
        //    string varcollegetype = GetCollegeType(model.Admission.CollegeName);
        //    int varsemesterID1 = SemesterID(model.Ledger.Semester);

        //    // ✅ Generate TransactionID and assign to Ledger
        //    model.Ledger.TransactionID = glblTransactionID();

        //    // Insert Ledger via stored procedure
        //    await using var inscmd = new SqlCommand("AddStudentsFeetest", con)
        //    {
        //        CommandType = CommandType.StoredProcedure
        //    };

        //    inscmd.Parameters.AddWithValue("@CollegeName", model.Admission.CollegeName ?? (object)DBNull.Value);
        //    inscmd.Parameters.AddWithValue("@DateEntry", model.Ledger.DateEntry ?? DateTime.Today);
        //    inscmd.Parameters.AddWithValue("@IDNo", model.Ledger.IDNo);
        //    inscmd.Parameters.AddWithValue("@StudentName", model.Admission.StudentName ?? (object)DBNull.Value);
        //    inscmd.Parameters.AddWithValue("@FatherName", model.Admission.FatherName ?? (object)DBNull.Value);
        //    inscmd.Parameters.AddWithValue("@MotherName", model.Admission.MotherName ?? (object)DBNull.Value);
        //    inscmd.Parameters.AddWithValue("@Course", model.Admission.Course ?? (object)DBNull.Value);
        //    inscmd.Parameters.AddWithValue("@Class", model.Admission.Class ?? (object)DBNull.Value);
        //    inscmd.Parameters.AddWithValue("@Batch", model.Admission.Batch);
        //    inscmd.Parameters.AddWithValue("@ClassRollNo", model.Admission.ClassRollNo ?? (object)DBNull.Value);
        //    inscmd.Parameters.AddWithValue("@UniRollNo", model.Admission.UniRollNo ?? (object)DBNull.Value);
        //    inscmd.Parameters.AddWithValue("@Semester", model.Ledger.Semester ?? (object)DBNull.Value);
        //    inscmd.Parameters.AddWithValue("@SemesterID", varsemesterID1);
        //    inscmd.Parameters.AddWithValue("@FeeCategory", model.Admission.FeeCategory ?? (object)DBNull.Value);
        //    inscmd.Parameters.AddWithValue("@Sex", model.Admission.Gender ?? (object)DBNull.Value);
        //    inscmd.Parameters.AddWithValue("@Particulars", model.Ledger.OnAccountOf ?? (object)DBNull.Value);
        //    inscmd.Parameters.AddWithValue("@LedgerName", "Fee");
        //    inscmd.Parameters.AddWithValue("@Credit", model.Ledger.Credit ?? 0);
        //    inscmd.Parameters.AddWithValue("@ReceiptNo", model.Ledger.ReceiptNo); // ✅ use generated ReceiptNo
        //    inscmd.Parameters.AddWithValue("@ReceiptType", "Multiple");
        //    inscmd.Parameters.AddWithValue("@TransactionType", "Credit");
        //    inscmd.Parameters.AddWithValue("@OnAccountOf", model.Ledger.OnAccountOf ?? (object)DBNull.Value);
        //    inscmd.Parameters.AddWithValue("@ModeOfPayment", model.Ledger.ModeOfPayment ?? (object)DBNull.Value);
        //    inscmd.Parameters.AddWithValue("@ChequeDraftNo", string.IsNullOrEmpty(model.Ledger.ChequeDraftNo) ? (object)DBNull.Value : model.Ledger.ChequeDraftNo);
        //    inscmd.Parameters.AddWithValue("@ChequeDraftBank", string.IsNullOrEmpty(model.Ledger.ChequeDraftBank) ? (object)DBNull.Value : model.Ledger.ChequeDraftBank);

        //    // ✅ Use the generated TransactionID
        //    inscmd.Parameters.AddWithValue("@TransactionID", model.Ledger.TransactionID);

        //    inscmd.Parameters.AddWithValue("@Session", model.Admission.Session ?? (object)DBNull.Value);
        //    inscmd.Parameters.AddWithValue("@UserID", varUserName);
        //    inscmd.Parameters.AddWithValue("@CashAmount", model.Ledger.CashAmount.HasValue ? model.Ledger.CashAmount.Value.ToString() : (object)DBNull.Value);

        //    long otherAmount = 0;
        //    if (model.Ledger.Credit.HasValue && model.Ledger.CashAmount.HasValue)
        //        otherAmount = model.Ledger.Credit.Value - model.Ledger.CashAmount.Value;

        //    inscmd.Parameters.AddWithValue("@OtherAmount", otherAmount > 0 ? (object)otherAmount.ToString() : DBNull.Value);
        //    inscmd.Parameters.AddWithValue("@Remarks", (model.Ledger.Credit.HasValue && model.Ledger.Credit.Value < 0) ? (object)"Refunded" : DBNull.Value);

        //    // ✅ Ledger me ReceiptNo already generate ho chuka, to ExecuteScalar ka result ignore kar sakte ho
        //    await inscmd.ExecuteNonQueryAsync();

        //    // ✅ Insert SubLedgers using same TransactionID and ReceiptNo
        //    if (model.FeeHeadDto != null && model.FeeHeadDto.Any())
        //    {
        //        var currentSession = ShowSession();
        //        foreach (var row in model.FeeHeadDto)
        //        {
        //            await using var subCmd = new SqlCommand(@"
        //    INSERT INTO SubLedgers
        //    (Session, CollegeName, TransactionType, TransactionID, LedgerName, ReceiptNo, Subhead, Credit, UserID)
        //    VALUES
        //    (@Session, @CollegeName, @TransactionType, @TransactionID, @LedgerName, @ReceiptNo, @Subhead, @Credit, @UserID)", con);

        //            subCmd.Parameters.AddWithValue("@Session", currentSession);
        //            subCmd.Parameters.AddWithValue("@CollegeName", model.Admission.CollegeName ?? (object)DBNull.Value);
        //            subCmd.Parameters.AddWithValue("@TransactionType", "Credit");

        //            // ✅ Use same TransactionID and ReceiptNo
        //            subCmd.Parameters.AddWithValue("@TransactionID", model.Ledger.TransactionID);
        //            subCmd.Parameters.AddWithValue("@LedgerName", "Fee");
        //            subCmd.Parameters.AddWithValue("@ReceiptNo", model.Ledger.ReceiptNo); // ✅ use Ledger's ReceiptNo

        //            subCmd.Parameters.AddWithValue("@Subhead", row.Head ?? (object)DBNull.Value);
        //            subCmd.Parameters.AddWithValue("@Credit", row.Credit);
        //            subCmd.Parameters.AddWithValue("@UserID", varUserName);

        //            await subCmd.ExecuteNonQueryAsync();
        //        }
        //    }

        //    return Ok(new { Message = "Record saved successfully", ReceiptNo = model.Ledger.ReceiptNo });
        //}







        [HttpPost]
        public async Task<IActionResult> btnSave(LedgerAdmissionViewModel model, string FeeDataJson)
        {
            if (!string.IsNullOrEmpty(FeeDataJson))
                model.FeeHeadDto = JsonConvert.DeserializeObject<List<FeeHeadDto>>(FeeDataJson);

            if (model.Ledger == null || model.Ledger.IDNo == 0)
                return BadRequest("Invalid student or ledger data.");

            string varUserName = User.Identity?.Name
                                 ?? HttpContext.Session.GetString("UserID")
                                 ?? "Unknown";

            // 1️⃣ Generate ReceiptNo
            model.Ledger.ReceiptNo = await CalcReceiptNo(
                model.Admission.CollegeName,
                "Fee",
                model.Admission.Session
            );

            model.Ledger.OnAccountOf ??= "Training Fee";
            model.Ledger.ModeOfPayment ??= "Cash";
            model.Ledger.DateEntry ??= DateTime.Today;

            await using var con = new SqlConnection(_bgietConnection);
            await con.OpenAsync();

            // Validate IDNo
            string sqlCheck = @"SELECT IDNo FROM Admissions WHERE IDNo=@IDNo";
            await using var cmdCheck = new SqlCommand(sqlCheck, con);
            cmdCheck.Parameters.AddWithValue("@IDNo", model.Ledger.IDNo);
            var idCheck = await cmdCheck.ExecuteScalarAsync();
            if (idCheck == null)
                return BadRequest("Invalid ID No.");

            int varSemesterID = SemesterID(model.Ledger.Semester);

            // 2️⃣ Generate TransactionID
            model.Ledger.TransactionID = glblTransactionID();

            // 3️⃣ Insert Ledger (initial Credit = 0)
            await using var inscmd = new SqlCommand("AddStudentsFeetest", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            // Add parameters
            inscmd.Parameters.AddWithValue("@CollegeName", model.Admission.CollegeName ?? (object)DBNull.Value);
            inscmd.Parameters.AddWithValue("@DateEntry", model.Ledger.DateEntry.Value);
            inscmd.Parameters.AddWithValue("@IDNo", model.Ledger.IDNo);
            inscmd.Parameters.AddWithValue("@StudentName", model.Admission.StudentName ?? (object)DBNull.Value);
            inscmd.Parameters.AddWithValue("@FatherName", model.Admission.FatherName ?? (object)DBNull.Value);
            inscmd.Parameters.AddWithValue("@MotherName", model.Admission.MotherName ?? (object)DBNull.Value);
            inscmd.Parameters.AddWithValue("@Course", model.Admission.Course ?? (object)DBNull.Value);
            inscmd.Parameters.AddWithValue("@Class", model.Admission.Class ?? (object)DBNull.Value);
            inscmd.Parameters.AddWithValue("@Batch", model.Admission.Batch);
            inscmd.Parameters.AddWithValue("@ClassRollNo", model.Admission.ClassRollNo ?? (object)DBNull.Value);
            inscmd.Parameters.AddWithValue("@UniRollNo", model.Admission.UniRollNo ?? (object)DBNull.Value);
            inscmd.Parameters.AddWithValue("@Semester", model.Ledger.Semester ?? (object)DBNull.Value);
            inscmd.Parameters.AddWithValue("@SemesterID", varSemesterID);
            inscmd.Parameters.AddWithValue("@FeeCategory", model.Admission.FeeCategory ?? (object)DBNull.Value);
            inscmd.Parameters.AddWithValue("@Sex", model.Admission.Gender ?? (object)DBNull.Value);
            inscmd.Parameters.AddWithValue("@Particulars", model.Ledger.OnAccountOf ?? (object)DBNull.Value);
            inscmd.Parameters.AddWithValue("@LedgerName", "Fee");
            inscmd.Parameters.AddWithValue("@Credit", 0m);
            inscmd.Parameters.AddWithValue("@ReceiptNo", model.Ledger.ReceiptNo);
            inscmd.Parameters.AddWithValue("@ReceiptType", "Multiple");
            inscmd.Parameters.AddWithValue("@TransactionType", "Credit");
            inscmd.Parameters.AddWithValue("@OnAccountOf", model.Ledger.OnAccountOf ?? (object)DBNull.Value);
            inscmd.Parameters.AddWithValue("@ModeOfPayment", model.Ledger.ModeOfPayment ?? (object)DBNull.Value);
            inscmd.Parameters.AddWithValue("@ChequeDraftNo", string.IsNullOrEmpty(model.Ledger.ChequeDraftNo) ? (object)DBNull.Value : model.Ledger.ChequeDraftNo);
            inscmd.Parameters.AddWithValue("@ChequeDraftBank", string.IsNullOrEmpty(model.Ledger.ChequeDraftBank) ? (object)DBNull.Value : model.Ledger.ChequeDraftBank);
            inscmd.Parameters.AddWithValue("@TransactionID", model.Ledger.TransactionID);
            inscmd.Parameters.AddWithValue("@Session", model.Admission.Session ?? (object)DBNull.Value);
            inscmd.Parameters.AddWithValue("@UserID", varUserName);
            inscmd.Parameters.AddWithValue("@CashAmount", model.Ledger.CashAmount ?? (object)DBNull.Value);

            long otherAmount = 0;
            if (model.Ledger.Credit.HasValue && model.Ledger.CashAmount.HasValue)
                otherAmount = model.Ledger.Credit.Value - model.Ledger.CashAmount.Value;

            inscmd.Parameters.AddWithValue("@OtherAmount", otherAmount > 0 ? (object)otherAmount : DBNull.Value);
            inscmd.Parameters.AddWithValue("@Remarks", (model.Ledger.Credit.HasValue && model.Ledger.Credit.Value < 0) ? (object)"Refunded" : DBNull.Value);

            await inscmd.ExecuteNonQueryAsync();

            // 4️⃣ Insert SubLedgers
            decimal totalCredit = 0;
            if (model.FeeHeadDto != null && model.FeeHeadDto.Any())
            {
                string currentSession = ShowSession();
                foreach (var fee in model.FeeHeadDto)
                {
                    await using var subCmd = new SqlCommand(@"
                INSERT INTO SubLedgers
                (Session, CollegeName, TransactionType, TransactionID, LedgerName, ReceiptNo, Subhead, Credit, UserID)
                VALUES
                (@Session, @CollegeName, @TransactionType, @TransactionID, @LedgerName, @ReceiptNo, @Subhead, @Credit, @UserID)", con);

                    subCmd.Parameters.AddWithValue("@Session", currentSession);
                    subCmd.Parameters.AddWithValue("@CollegeName", model.Admission.CollegeName ?? (object)DBNull.Value);
                    subCmd.Parameters.AddWithValue("@TransactionType", "Credit");
                    subCmd.Parameters.AddWithValue("@TransactionID", model.Ledger.TransactionID);
                    subCmd.Parameters.AddWithValue("@LedgerName", "Fee");
                    subCmd.Parameters.AddWithValue("@ReceiptNo", model.Ledger.ReceiptNo);
                    subCmd.Parameters.AddWithValue("@Subhead", fee.Head ?? (object)DBNull.Value);
                    subCmd.Parameters.AddWithValue("@Credit", fee.Credit ?? 0m);
                    subCmd.Parameters.AddWithValue("@UserID", varUserName);

                    await subCmd.ExecuteNonQueryAsync();

                    totalCredit += fee.Credit ?? 0m;
                }
            }

            // 5️⃣ Update Ledger with total Credit
            string updateLedgerSql = @"UPDATE Ledger SET Credit=@Credit WHERE TransactionID=@TransactionID";
            await using var updateCmd = new SqlCommand(updateLedgerSql, con);
            updateCmd.Parameters.AddWithValue("@Credit", totalCredit);
            updateCmd.Parameters.AddWithValue("@TransactionID", model.Ledger.TransactionID);
            await updateCmd.ExecuteNonQueryAsync();

            // 6️⃣ Generate PDF
            byte[] pdfBytes = GenerateFeeReceiptPdf(model, totalCredit);
            return File(pdfBytes, "application/pdf", $"FeeReceipt_{model.Ledger.ReceiptNo}.pdf");
        }
        public byte[] GenerateFeeReceiptPdf(LedgerAdmissionViewModel model, decimal totalCredit)
        {
            using var ms = new MemoryStream();
            var document = new Document(PageSize.A4, 40, 40, 40, 40);
            var writer = PdfWriter.GetInstance(document, ms);
            document.Open();

            // Fonts
            var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14);
            var subTitleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);
            var normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);
            var boldFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
            var underlineFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.UNDERLINE);

            // 1. University logo and header
            var logoPath = "D:\\sarita\\Projects\\testAccountThinknext\\ThinknextSoft\\wwwroot\\images\\livedemo.png";

            if (System.IO.File.Exists(logoPath))
            {
                var logo = Image.GetInstance(logoPath);
                logo.ScaleToFit(60f, 60f);
                logo.SetAbsolutePosition(document.LeftMargin, document.PageSize.Height - 80);
                document.Add(logo);
            }

            // Header Title (Centered, bold)
            var headerTable = new PdfPTable(1) { WidthPercentage = 100 };
            var uniNameCell = new PdfPCell(new Phrase("Guru Kashi University", titleFont)) { Border = Rectangle.NO_BORDER, HorizontalAlignment = Element.ALIGN_CENTER };
            var facultyCell = new PdfPCell(new Phrase("Faculty of Agriculture", titleFont)) { Border = Rectangle.NO_BORDER, HorizontalAlignment = Element.ALIGN_CENTER };
            headerTable.AddCell(uniNameCell);
            headerTable.AddCell(facultyCell);
            document.Add(headerTable);

            document.Add(new Paragraph("\n")); // Space

            // 2. Receipt No and Date (aligned left and right)
            var receiptDateTable = new PdfPTable(2) { WidthPercentage = 100 };
            receiptDateTable.SetWidths(new float[] { 1f, 1f });

            var receiptNoPhrase = new Phrase($"Receipt No : {model.Ledger.ReceiptNo}", boldFont);
            var datePhrase = new Phrase($"Date : {model.Ledger.DateEntry?.ToString("dd-MM-yyyy")}", boldFont);

            var receiptCell = new PdfPCell(receiptNoPhrase) { Border = Rectangle.NO_BORDER, HorizontalAlignment = Element.ALIGN_LEFT };
            var dateCell = new PdfPCell(datePhrase) { Border = Rectangle.NO_BORDER, HorizontalAlignment = Element.ALIGN_RIGHT };

            receiptDateTable.AddCell(receiptCell);
            receiptDateTable.AddCell(dateCell);
            document.Add(receiptDateTable);

            document.Add(new Paragraph("\n"));

            // 3. Student & Course Details table
            var detailsTable = new PdfPTable(4) { WidthPercentage = 100 };
            // Adjusted widths: labels narrow, values wider for neat alignment
            // Adjusted widths: more room for each value column
            detailsTable.SetWidths(new float[] { 2.3f, 5.5f, 1.5f, 5.5f });

            // Helper method for label and value cells with no-wrap on labels
            void AddDetailRow(string label1, string value1, string label2, string value2)
            {
                PdfPCell CreateLabelCell(string text)
                {
                    // Replace spaces with non-breaking spaces to prevent breaking inside the label
                    string noBreakText = text?.Replace(" ", "\u00A0") ?? "";

                    return new PdfPCell(new Phrase(noBreakText, boldFont))
                    {
                        Border = Rectangle.NO_BORDER,
                        NoWrap = true,                // Prevent line breaking in labels
                        Padding = 5,
                        VerticalAlignment = Element.ALIGN_MIDDLE,
                        HorizontalAlignment = Element.ALIGN_LEFT
                    };
                }

                PdfPCell CreateValueCell(string text)
                {
                    return new PdfPCell(new Phrase(text ?? "", underlineFont))
                    {
                        Border = Rectangle.NO_BORDER,
                        Padding = 5,
                        VerticalAlignment = Element.ALIGN_MIDDLE,
                        HorizontalAlignment = Element.ALIGN_LEFT
                    };
                }

                detailsTable.AddCell(CreateLabelCell(label1));
                detailsTable.AddCell(CreateValueCell(value1));
                detailsTable.AddCell(CreateLabelCell(label2));
                detailsTable.AddCell(CreateValueCell(value2));
            }

            // Adding rows, note empty label and value in first row 2nd column as you had before
            AddDetailRow("Received From:", $"{model.Admission.StudentName} S/o Mr. {model.Admission.FatherName}", "", null);
            AddDetailRow("Course:", model.Admission.Course, "Batch:", model.Admission.Batch.ToString());
            AddDetailRow("Class Roll No.:", model.Admission.ClassRollNo, "ID/Reg. No.:", model.Admission.IDNo.ToString());
            AddDetailRow("On Account of:", model.Ledger.OnAccountOf ?? "First Semester( Fee )", "Uni Roll No.:", model.Admission.UniRollNo);

            document.Add(detailsTable);

            document.Add(new Paragraph("\n"));

            // 4. Fee Table Header
            var feeTable = new PdfPTable(3) { WidthPercentage = 100 };
            feeTable.SetWidths(new float[] { 1f, 7f, 2f });

            PdfPCell CreateHeaderCell(string text)
            {
                return new PdfPCell(new Phrase(text, boldFont))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    BackgroundColor = BaseColor.LIGHT_GRAY,
                    Padding = 5
                };
            }

            feeTable.AddCell(CreateHeaderCell("S. No."));
            feeTable.AddCell(CreateHeaderCell("Particulars"));
            feeTable.AddCell(CreateHeaderCell("Amount"));

            // Add fee rows dynamically from FeeHeadDto
            int serial = 1;
            if (model.FeeHeadDto != null && model.FeeHeadDto.Any())
            {
                foreach (var fee in model.FeeHeadDto)
                {
                    feeTable.AddCell(new PdfPCell(new Phrase(serial++.ToString(), normalFont)) { HorizontalAlignment = Element.ALIGN_CENTER, Padding = 5 });
                    feeTable.AddCell(new PdfPCell(new Phrase(fee.Head ?? "", normalFont)) { Padding = 5 });
                    feeTable.AddCell(new PdfPCell(new Phrase((fee.Credit ?? 0m).ToString("F2"), normalFont)) { HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });
                }
            }

            // Add total row
            var totalLabelCell = new PdfPCell(new Phrase("Total :", boldFont))
            {
                Colspan = 2,
                HorizontalAlignment = Element.ALIGN_RIGHT,
                Padding = 5
            };
            feeTable.AddCell(totalLabelCell);
            var totalAmountCell = new PdfPCell(new Phrase(totalCredit.ToString("F2"), boldFont))
            {
                HorizontalAlignment = Element.ALIGN_RIGHT,
                Padding = 5
            };
            feeTable.AddCell(totalAmountCell);

            document.Add(feeTable);

            document.Add(new Paragraph("\n"));

            // 5. Footer: Amount in words and mode of payment
            string AmountInWords(decimal amount)
            {
                // You can implement a full number-to-words here; for brevity, a simple placeholder:
                return NumberToWords((long)amount) + " Only";
            }

            string NumberToWords(long number)
            {
                if (number == 0)
                    return "Zero";

                if (number < 0)
                    return "Minus " + NumberToWords(Math.Abs(number));

                string words = "";

                if ((number / 10000000) > 0)
                {
                    words += NumberToWords(number / 10000000) + " Crore ";
                    number %= 10000000;
                }

                if ((number / 100000) > 0)
                {
                    words += NumberToWords(number / 100000) + " Lakh ";
                    number %= 100000;
                }

                if ((number / 1000) > 0)
                {
                    words += NumberToWords(number / 1000) + " Thousand ";
                    number %= 1000;
                }

                if ((number / 100) > 0)
                {
                    words += NumberToWords(number / 100) + " Hundred ";
                    number %= 100;
                }

                if (number > 0)
                {
                    var unitsMap = new[] {
        "Zero", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten",
        "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen"
    };
                    var tensMap = new[] {
        "Zero", "Ten", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety"
    };

                    if (number < 20)
                        words += unitsMap[number];
                    else
                    {
                        words += tensMap[number / 10];
                        if ((number % 10) > 0)
                            words += " " + unitsMap[number % 10];
                    }
                }

                return words.Trim();
            }

            var footerTable = new PdfPTable(2) { WidthPercentage = 100 };
            footerTable.SetWidths(new float[] { 6f, 4f });

            var amountWords = AmountInWords(totalCredit);
            var receivedRsCell = new PdfPCell(new Phrase($"Received Rs. {amountWords}", boldFont)) { Border = Rectangle.NO_BORDER, Padding = 5, HorizontalAlignment = Element.ALIGN_LEFT };

            var byCashCell = new PdfPCell(new Phrase("By (Cash)", boldFont)) { Border = Rectangle.NO_BORDER, Padding = 5, HorizontalAlignment = Element.ALIGN_RIGHT };

            footerTable.AddCell(receivedRsCell);
            footerTable.AddCell(byCashCell);

            document.Add(footerTable);

            document.Add(new Paragraph("\n\n"));

            // 6. Cashier signature space
            var cashierTable = new PdfPTable(1) { WidthPercentage = 100 };
            var cashierCell = new PdfPCell(new Phrase("Cashier", boldFont))
            {
                Border = Rectangle.NO_BORDER,
                HorizontalAlignment = Element.ALIGN_RIGHT,
                PaddingRight = 30f
            };
            cashierTable.AddCell(cashierCell);
            document.Add(cashierTable);

            // 7. Disclaimer
            var disclaimer = new Paragraph("The data is provisional it may change", FontFactory.GetFont(FontFactory.HELVETICA_OBLIQUE, 8));
            disclaimer.Alignment = Element.ALIGN_LEFT;
            document.Add(disclaimer);

            document.Close();

            return ms.ToArray();
        }



























        //===========================================================/////////////////////////







        //[HttpPost]
        //public async Task<IActionResult> btnSave(LedgerAdmissionViewModel model, string FeeDataJson)
        //{
        //    if (!string.IsNullOrEmpty(FeeDataJson))
        //        model.FeeHeadDto = JsonConvert.DeserializeObject<List<FeeHeadDto>>(FeeDataJson);

        //    if (model.Ledger == null || model.Ledger.IDNo == 0)
        //        return BadRequest("Invalid student or ledger data.");

        //    string varUserName = User.Identity.Name ?? HttpContext.Session.GetString("UserID") ?? "Unknown";

        //    // 1️⃣ Generate ReceiptNo
        //    model.Ledger.ReceiptNo = await CalcReceiptNo(
        //        model.Admission.CollegeName,
        //        "Fee",
        //        model.Admission.Session
        //    );

        //    model.Ledger.OnAccountOf ??= "Training Fee";
        //    model.Ledger.ModeOfPayment ??= "Cash";
        //    model.Ledger.DateEntry ??= DateTime.Today;

        //    await using var con = new SqlConnection(_bgietConnection);
        //    await con.OpenAsync();

        //    // Validate IDNo
        //    string sqlCheck = @"SELECT IDNo FROM Admissions WHERE IDNo=@IDNo";
        //    await using var cmdCheck = new SqlCommand(sqlCheck, con);
        //    cmdCheck.Parameters.AddWithValue("@IDNo", model.Ledger.IDNo);
        //    var idCheck = await cmdCheck.ExecuteScalarAsync();
        //    if (idCheck == null)
        //        return BadRequest("Invalid ID No.");

        //    int varsemesterID1 = SemesterID(model.Ledger.Semester);

        //    // 2️⃣ Generate TransactionID
        //    model.Ledger.TransactionID = glblTransactionID();

        //    // 3️⃣ Insert Ledger (initial Credit = 0, update later)
        //    await using var inscmd = new SqlCommand("AddStudentsFeetest", con)
        //    {
        //        CommandType = CommandType.StoredProcedure
        //    };

        //    inscmd.Parameters.AddWithValue("@CollegeName", model.Admission.CollegeName ?? (object)DBNull.Value);
        //    inscmd.Parameters.AddWithValue("@DateEntry", model.Ledger.DateEntry ?? DateTime.Today);
        //    inscmd.Parameters.AddWithValue("@IDNo", model.Ledger.IDNo);
        //    inscmd.Parameters.AddWithValue("@StudentName", model.Admission.StudentName ?? (object)DBNull.Value);
        //    inscmd.Parameters.AddWithValue("@FatherName", model.Admission.FatherName ?? (object)DBNull.Value);
        //    inscmd.Parameters.AddWithValue("@MotherName", model.Admission.MotherName ?? (object)DBNull.Value);
        //    inscmd.Parameters.AddWithValue("@Course", model.Admission.Course ?? (object)DBNull.Value);
        //    inscmd.Parameters.AddWithValue("@Class", model.Admission.Class ?? (object)DBNull.Value);
        //    inscmd.Parameters.AddWithValue("@Batch", model.Admission.Batch);
        //    inscmd.Parameters.AddWithValue("@ClassRollNo", model.Admission.ClassRollNo ?? (object)DBNull.Value);
        //    inscmd.Parameters.AddWithValue("@UniRollNo", model.Admission.UniRollNo ?? (object)DBNull.Value);
        //    inscmd.Parameters.AddWithValue("@Semester", model.Ledger.Semester ?? (object)DBNull.Value);
        //    inscmd.Parameters.AddWithValue("@SemesterID", varsemesterID1);
        //    inscmd.Parameters.AddWithValue("@FeeCategory", model.Admission.FeeCategory ?? (object)DBNull.Value);
        //    inscmd.Parameters.AddWithValue("@Sex", model.Admission.Gender ?? (object)DBNull.Value);
        //    inscmd.Parameters.AddWithValue("@Particulars", model.Ledger.OnAccountOf ?? (object)DBNull.Value);
        //    inscmd.Parameters.AddWithValue("@LedgerName", "Fee");
        //    inscmd.Parameters.AddWithValue("@Credit", 0m); // temporary
        //    inscmd.Parameters.AddWithValue("@ReceiptNo", model.Ledger.ReceiptNo);
        //    inscmd.Parameters.AddWithValue("@ReceiptType", "Multiple");
        //    inscmd.Parameters.AddWithValue("@TransactionType", "Credit");
        //    inscmd.Parameters.AddWithValue("@OnAccountOf", model.Ledger.OnAccountOf ?? (object)DBNull.Value);
        //    inscmd.Parameters.AddWithValue("@ModeOfPayment", model.Ledger.ModeOfPayment ?? (object)DBNull.Value);
        //    inscmd.Parameters.AddWithValue("@ChequeDraftNo", string.IsNullOrEmpty(model.Ledger.ChequeDraftNo) ? (object)DBNull.Value : model.Ledger.ChequeDraftNo);
        //    inscmd.Parameters.AddWithValue("@ChequeDraftBank", string.IsNullOrEmpty(model.Ledger.ChequeDraftBank) ? (object)DBNull.Value : model.Ledger.ChequeDraftBank);
        //    inscmd.Parameters.AddWithValue("@TransactionID", model.Ledger.TransactionID);
        //    inscmd.Parameters.AddWithValue("@Session", model.Admission.Session ?? (object)DBNull.Value);
        //    inscmd.Parameters.AddWithValue("@UserID", varUserName);

        //    // ✅ CashAmount proper null-safe numeric
        //    inscmd.Parameters.AddWithValue(
        //        "@CashAmount",
        //        model.Ledger.CashAmount.HasValue ? (object)model.Ledger.CashAmount.Value : DBNull.Value
        //    );

        //    long otherAmount = 0;
        //    if (model.Ledger.Credit.HasValue && model.Ledger.CashAmount.HasValue)
        //        otherAmount = model.Ledger.Credit.Value - model.Ledger.CashAmount.Value;

        //    inscmd.Parameters.AddWithValue("@OtherAmount", otherAmount > 0 ? (object)otherAmount : DBNull.Value);
        //    inscmd.Parameters.AddWithValue("@Remarks", (model.Ledger.Credit.HasValue && model.Ledger.Credit.Value < 0) ? (object)"Refunded" : DBNull.Value);

        //    await inscmd.ExecuteNonQueryAsync();

        //    // 4️⃣ Insert SubLedgers and calculate total Credit
        //    decimal totalCredit = 0;
        //    if (model.FeeHeadDto != null && model.FeeHeadDto.Any())
        //    {
        //        var currentSession = ShowSession();
        //        foreach (var row in model.FeeHeadDto)
        //        {
        //            await using var subCmd = new SqlCommand(@"
        //        INSERT INTO SubLedgers
        //        (Session, CollegeName, TransactionType, TransactionID, LedgerName, ReceiptNo, Subhead, Credit, UserID)
        //        VALUES
        //        (@Session, @CollegeName, @TransactionType, @TransactionID, @LedgerName, @ReceiptNo, @Subhead, @Credit, @UserID)", con);

        //            subCmd.Parameters.AddWithValue("@Session", currentSession);
        //            subCmd.Parameters.AddWithValue("@CollegeName", model.Admission.CollegeName ?? (object)DBNull.Value);
        //            subCmd.Parameters.AddWithValue("@TransactionType", "Credit");
        //            subCmd.Parameters.AddWithValue("@TransactionID", model.Ledger.TransactionID);
        //            subCmd.Parameters.AddWithValue("@LedgerName", "Fee");
        //            subCmd.Parameters.AddWithValue("@ReceiptNo", model.Ledger.ReceiptNo);
        //            subCmd.Parameters.AddWithValue("@Subhead", row.Head ?? (object)DBNull.Value);
        //            subCmd.Parameters.AddWithValue("@Credit", row.Credit ?? 0m);
        //            subCmd.Parameters.AddWithValue("@UserID", varUserName);

        //            await subCmd.ExecuteNonQueryAsync();

        //            totalCredit += row.Credit ?? 0m; // null safe
        //        }
        //    }

        //    // 5️⃣ Update Ledger with totalCredit
        //    string updateLedgerSql = @"UPDATE Ledger 
        //                       SET Credit=@Credit 
        //                       WHERE TransactionID=@TransactionID";
        //    await using var updateCmd = new SqlCommand(updateLedgerSql, con);
        //    updateCmd.Parameters.AddWithValue("@Credit", totalCredit);
        //    updateCmd.Parameters.AddWithValue("@TransactionID", model.Ledger.TransactionID);
        //    await updateCmd.ExecuteNonQueryAsync();

        //    return Ok(new { Message = "Record saved successfully", ReceiptNo = model.Ledger.ReceiptNo, TotalCredit = totalCredit });
        //}


        private List<FeeHeadDto> GetFeeHeads(string collegeName, string course, string batch, string semester, string feeCategory)
        {
            var list = new List<FeeHeadDto>();

            using (var con = new SqlConnection(_bgietConnection))
            {
                con.Open();

                // ⚠ अब FeeStructure नहीं, SubLedgers से ले रहे हैं
                string sql = @"
            SELECT DISTINCT Subhead AS Head, 
                            0 AS SubHeadID, 
                            ISNULL(Credit, 0) AS CreditAmount
            FROM SubLedgers
            WHERE CollegeName = @CollegeName
              AND LedgerName = 'Fee'
              AND TransactionType = 'Credit'
              AND ISNULL(Credit,0) > 0";

                using (var cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@CollegeName", collegeName ?? (object)DBNull.Value);

                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            list.Add(new FeeHeadDto
                            {
                                Head = dr["Head"].ToString(),
                                SubHeadID = Convert.ToInt32(dr["SubHeadID"]),
                                Credit = Convert.ToDecimal(dr["CreditAmount"])
                            });
                        }
                    }
                }
            }

            return list;
        }

        public static string Words_1_all(decimal num)
        {
            string[] power_name = { "Trillion", "Billion", "Crore", "Lakh", "Thousand", "" };
            decimal[] power_value = { 1000000000000, 1000000000, 10000000, 100000, 1000, 1 };
            string result = "";
            string nm = num < 0 ? "-" : "";
            if (num < 0) num = Math.Abs(num);

            for (int i = 0; i < power_name.Length; i++)
            {
                if (num >= power_value[i])
                {
                    int digits = (int)(Math.Floor(num / power_value[i]));
                    if (!string.IsNullOrEmpty(result)) result += ", ";
                    result += Words_1_999(digits) + " " + power_name[i];
                    num -= digits * power_value[i];
                }
            }

            if (nm == "-") result = "Refund " + result;

            return result.Trim();
        }

        // Helper function for 1-999
        public static string Words_1_999(int num)
        {
            string[] units = { "", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten",
                       "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen",
                       "Eighteen", "Nineteen" };
            string[] tens = { "", "", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };

            if (num == 0) return "";
            if (num < 20) return units[num];
            if (num < 100) return tens[num / 10] + (num % 10 != 0 ? " " + units[num % 10] : "");
            return units[num / 100] + " Hundred" + (num % 100 != 0 ? " " + Words_1_999(num % 100) : "");
        }


        public int GetNoofCopies(string collegeName)
        {
            using var con = new SqlConnection(_bgietConnection);
            con.Open();
            using var cmd = new SqlCommand("SELECT NumberOfCopies FROM MasterPrintCopies WHERE CollegeName=@CollegeName", con);
            cmd.Parameters.AddWithValue("@CollegeName", collegeName);
            var result = cmd.ExecuteScalar();
            return result != null && result != DBNull.Value ? Convert.ToInt32(result) : 0;
        }


        public string GetAddressLine1(string collegeName)
        {
            if (string.IsNullOrEmpty(collegeName)) return "";
            using var con = new SqlConnection(_bgietConnection);
            con.Open();
            using var cmd = new SqlCommand("SELECT AddressLine1 FROM MasterCollege WHERE CollegeName=@CollegeName", con);
            cmd.Parameters.AddWithValue("@CollegeName", collegeName);
            var result = cmd.ExecuteScalar();
            return result != null && result != DBNull.Value ? result.ToString() : "";
        }


        public  string GetAddressLine2(string collegeName)
        {
            if (string.IsNullOrEmpty(collegeName)) return "";
            using var con = new SqlConnection(_bgietConnection);
            con.Open();
            using var cmd = new SqlCommand("SELECT AddressLine2 FROM MasterCollege WHERE CollegeName=@CollegeName", con);
            cmd.Parameters.AddWithValue("@CollegeName", collegeName);
            var result = cmd.ExecuteScalar();
            return result != null && result != DBNull.Value ? result.ToString() : "";
        }
        public  DataTable GetReceipt(string collegeName, long idNo, long transactionID, long receiptNo, string session)
        {
            using var con = new SqlConnection(_bgietConnection);
            using var cmd = new SqlCommand("GetReceipt", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@CollegeName", collegeName);
            cmd.Parameters.AddWithValue("@IDNo", idNo);
            cmd.Parameters.AddWithValue("@TransactionID", transactionID);
            cmd.Parameters.AddWithValue("@ReceiptNo", receiptNo);
            cmd.Parameters.AddWithValue("@Session", session);

            using var da = new SqlDataAdapter(cmd);
            var dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public  DataTable GetReceiptRefund(string collegeName, long idNo, long transactionID, long receiptNo, string session)
        {
            using var con = new SqlConnection(_bgietConnection);
            using var cmd = new SqlCommand("GetReceiptRefund", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@CollegeName", collegeName);
            cmd.Parameters.AddWithValue("@IDNo", idNo);
            cmd.Parameters.AddWithValue("@TransactionID", transactionID);
            cmd.Parameters.AddWithValue("@ReceiptNo", receiptNo);
            cmd.Parameters.AddWithValue("@Session", session);

            using var da = new SqlDataAdapter(cmd);
            var dt = new DataTable();
            da.Fill(dt);
            return dt;
        }


        public long glblTransactionID()
        {
            long transactionID = 0;

            using (var con = new SqlConnection(_bgietConnection))
            {
                con.Open();
                using (var cmd = new SqlCommand("SELECT MAX(TransactionID) FROM Ledger", con))
                {
                    var result = cmd.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                    {
                        transactionID = 1;
                    }
                    else
                    {
                        transactionID = Convert.ToInt64(result) + 1;
                    }
                }
            }

            return transactionID;
        }

        // GetCollegeType: Returns the CollegeType from MasterCollege table
        public string GetCollegeType(string collegeName)
        {
            if (string.IsNullOrEmpty(collegeName))
                return "";

            string collegeType = "";
            using (var con = new SqlConnection(_bgietConnection))
            {
                con.Open();
                using (var cmd = new SqlCommand("SELECT CollegeType FROM MasterCollege WHERE CollegeName=@CollegeName", con))
                {
                    cmd.Parameters.AddWithValue("@CollegeName", collegeName);
                    var result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        collegeType = result.ToString();
                }
            }
            return collegeType;
        }

        // SemesterID: Returns the numeric ID of the semester based on its name
        public int SemesterID(string semesterName)
        {
            if (string.IsNullOrEmpty(semesterName))
                return 0;

            return semesterName.ToLower() switch
            {
                "first" => 1,
                "second" => 2,
                "third" => 3,
                "fourth" => 4,
                "fifth" => 5,
                "sixth" => 6,
                "seventh" => 7,
                "eight" => 8,
                "ninth" => 9,
                "tenth" => 10,
                _ => 0
            };
        }

        public void AddDevelopmentFund(string collegeName, string course, int batch, string semester, string feeCategory,
    int receiptNo, long idNo, string studentName, string fatherName, DateTime receiptDate)
        {
            using var con = new SqlConnection(_bgietConnection);
            con.Open();

            // Fetch MasterDevFund record
            var dt = new DataTable();
            using (var da = new SqlDataAdapter(
                "SELECT * FROM MasterDevFund WHERE CollegeName=@CollegeName AND Course=@Course AND Batch=@Batch AND Semester=@Semester AND FeeCategory=@FeeCategory",
                con))
            {
                da.SelectCommand.Parameters.AddWithValue("@CollegeName", collegeName);
                da.SelectCommand.Parameters.AddWithValue("@Course", course);
                da.SelectCommand.Parameters.AddWithValue("@Batch", batch);
                da.SelectCommand.Parameters.AddWithValue("@Semester", semester);
                da.SelectCommand.Parameters.AddWithValue("@FeeCategory", feeCategory);
                da.Fill(dt);
            }

            if (dt.Rows.Count == 0) return;

            var row = dt.Rows[0];
            using var cmd = new SqlCommand(@"
        INSERT INTO DevelopmentFund
        (Session, CollegeName, ReceiptDate, ReceiptNo, IDNo, StudentName, Course, Batch, Semester, FeeCategory,
         FatherName, Laboratory, Workshop, ComputerAndPeripherals, ITConnectivity, CivilWorks,
         FacultyImprovementProgram, ImprovementLibraryFacilities, EducationalTour,
         DailyConsumableGoodsForPracticals, Contingency, Total)
        VALUES
        (@Session, @CollegeName, @ReceiptDate, @ReceiptNo, @IDNo, @StudentName, @Course, @Batch, @Semester, @FeeCategory,
         @FatherName, @Laboratory, @Workshop, @ComputerAndPeripherals, @ITConnectivity, @CivilWorks,
         @FacultyImprovementProgram, @ImprovementLibraryFacilities, @EducationalTour,
         @DailyConsumableGoodsForPracticals, @Contingency, @Total)", con);

            cmd.Parameters.AddWithValue("@Session", ShowSession()); // aapka method
            cmd.Parameters.AddWithValue("@CollegeName", collegeName ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@ReceiptDate", receiptDate);
            cmd.Parameters.AddWithValue("@ReceiptNo", receiptNo);
            cmd.Parameters.AddWithValue("@IDNo", idNo);
            cmd.Parameters.AddWithValue("@StudentName", studentName ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Course", course ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Batch", batch);
            cmd.Parameters.AddWithValue("@Semester", semester ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@FeeCategory", feeCategory ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@FatherName", fatherName ?? (object)DBNull.Value);

            // Fund columns from MasterDevFund
            cmd.Parameters.AddWithValue("@Laboratory", row["Laboratory"] ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Workshop", row["WorkShop"] ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ComputerAndPeripherals", row["ComputerAndPeripherals"] ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ITConnectivity", row["ITConnectivity"] ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@CivilWorks", row["CivilWorks"] ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@FacultyImprovementProgram", row["FacultyImprovementProgram"] ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ImprovementLibraryFacilities", row["ImprovementLibraryFacilities"] ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@EducationalTour", row["EducationalTour"] ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@DailyConsumableGoodsForPracticals", row["DailyConsumableGoodsForPracticals"] ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Contingency", row["Contingency"] ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Total", row["Total"] ?? DBNull.Value);

            cmd.ExecuteNonQuery();
        }

        public void AddStudentActivityFund(string collegeName, string course, int batch, string semester, string feeCategory,
            int receiptNo, long idNo, string studentName, string fatherName, DateTime receiptDate)
        {
            using var con = new SqlConnection(_bgietConnection);
            con.Open();

            // Fetch MasterStudentActivityFund record
            var dt = new DataTable();
            using (var da = new SqlDataAdapter(
                "SELECT * FROM MasterStudentActivityFund WHERE CollegeName=@CollegeName AND Course=@Course AND Batch=@Batch AND Semester=@Semester AND FeeCategory=@FeeCategory",
                con))
            {
                da.SelectCommand.Parameters.AddWithValue("@CollegeName", collegeName);
                da.SelectCommand.Parameters.AddWithValue("@Course", course);
                da.SelectCommand.Parameters.AddWithValue("@Batch", batch);
                da.SelectCommand.Parameters.AddWithValue("@Semester", semester);
                da.SelectCommand.Parameters.AddWithValue("@FeeCategory", feeCategory);
                da.Fill(dt);
            }

            if (dt.Rows.Count == 0) return;

            var row = dt.Rows[0];
            using var cmd = new SqlCommand(@"
        INSERT INTO StudentActivityFund
        (Session, CollegeName, ReceiptDate, ReceiptNo, IDNo, StudentName, Course, Batch, Semester, FeeCategory,
         StudentFund, AnnualCultureFund, AudioVisual, CommonRoom, LibraryFund, MagazineCharge,
         NCCNSS, CycleScooterCharge, MedicalFund, DrawingBoard, GeneralMaintenance, Recreation,
         StudentChapter, StationeryCharge, ValedictoryFund, IdentityCard, RefundableSecurity, Total)
        VALUES
        (@Session, @CollegeName, @ReceiptDate, @ReceiptNo, @IDNo, @StudentName, @Course, @Batch, @Semester, @FeeCategory,
         @StudentFund, @AnnualCultureFund, @AudioVisual, @CommonRoom, @LibraryFund, @MagazineCharge,
         @NCCNSS, @CycleScooterCharge, @MedicalFund, @DrawingBoard, @GeneralMaintenance, @Recreation,
         @StudentChapter, @StationeryCharge, @ValedictoryFund, @IdentityCard, @RefundableSecurity, @Total)", con);

            cmd.Parameters.AddWithValue("@Session", ShowSession());
            cmd.Parameters.AddWithValue("@CollegeName", collegeName ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@ReceiptDate", receiptDate);
            cmd.Parameters.AddWithValue("@ReceiptNo", receiptNo);
            cmd.Parameters.AddWithValue("@IDNo", idNo);
            cmd.Parameters.AddWithValue("@StudentName", studentName ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Course", course ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Batch", batch);
            cmd.Parameters.AddWithValue("@Semester", semester ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@FeeCategory", feeCategory ?? (object)DBNull.Value);

            // Fund columns
            string[] fundColumns = {
        "StudentFund","AnnualCultureFund","AudioVisual","CommonRoom","LibraryFund","MagazineCharge",
        "NCCNSS","CycleScooterCharge","MedicalFund","DrawingBoard","GeneralMaintenance","Recreation",
        "StudentChapter","StationeryCharge","ValedictoryFund","IdentityCard","RefundableSecurity","Total"
    };

            foreach (var col in fundColumns)
            {
                cmd.Parameters.AddWithValue("@" + col, row[col] ?? DBNull.Value);
            }

            cmd.ExecuteNonQuery();
        }
        public string ShowSession()
        {
            string currentSession = string.Empty;

            using (var con = new SqlConnection(_bgietConnection))
            {
                string sql = "select * from MasterSession order by CurrentSession desc";

                using (var cmd = new SqlCommand(sql, con))
                {
                    con.Open();
                    var result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        currentSession = result.ToString();
                    }
                }
            }

            return currentSession;
        }





















        [HttpPost]
        public async Task<IActionResult> SemesterFeeDetails(string course, string collegeName, string batch, string semester, string feeCategory, string studentID)
        {
            var dt = ShowDebits(collegeName, course, batch, semester, feeCategory);
            var feeList = new List<SemesterFeeViewModel>();

            foreach (DataRow row in dt.Rows)
            {
                var head = row["Head"].ToString();

                long balance = BalanceHeadAmount(head, studentID, collegeName);

                // Correct method call
                long concession = await GetConcessionAmountAsync(head, studentID, collegeName);

                long annualFeeAmount = row["Debit"] != DBNull.Value ? Convert.ToInt64(row["Debit"]) : 0;

                feeList.Add(new SemesterFeeViewModel
                {
                    Head = head,
                    Credit = balance,
                    Debit = annualFeeAmount,
                    BalanceHeadWise = balance,
                    Concession = concession,
                    ID = row["ID"] != DBNull.Value ? Convert.ToInt32(row["ID"]) : 0
                });
            }

            var totals = new
            {
                TotalCredit = feeList.Sum(f => f.Credit),
                TotalDebit = feeList.Sum(f => f.Debit),
                TotalBalance = feeList.Sum(f => f.BalanceHeadWise),
                TotalConcession = feeList.Sum(f => f.Concession)
            };

            return Json(new { feeHeads = feeList, totals });
        }
        private DataTable ShowDebits(string collegeName, string course, string batch, string semester, string feeCategory)
        {
            var dt = new DataTable();
            using var con = new SqlConnection(_bgietConnection);
            con.Open();

            string sql = @"
        SELECT DISTINCT MasterHeads.Head, 
                        MasterAnnualFee.Amount AS Debit,  --  Debit AnnualFee 
                        MasterHeads.ID 
        FROM MasterHeads 
        LEFT JOIN MasterAnnualFee 
        ON MasterHeads.CollegeName = MasterAnnualFee.CollegeName 
        AND MasterHeads.Head = MasterAnnualFee.Head
        AND MasterAnnualFee.CollegeName = @CollegeName";

            if (!string.IsNullOrEmpty(course)) sql += " AND MasterAnnualFee.Course = @Course";
            if (!string.IsNullOrEmpty(batch)) sql += " AND MasterAnnualFee.Batch = @Batch";
            if (!string.IsNullOrEmpty(semester)) sql += " AND MasterAnnualFee.Semester = @Semester";
            if (!string.IsNullOrEmpty(feeCategory)) sql += " AND MasterAnnualFee.FeeCategory = @FeeCategoryId";

            sql += " WHERE MasterHeads.CollegeName = @CollegeName ORDER BY MasterHeads.ID";

            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@CollegeName", collegeName);
            cmd.Parameters.AddWithValue("@Course", course ?? "");
            cmd.Parameters.AddWithValue("@Batch", batch ?? "");
            cmd.Parameters.AddWithValue("@Semester", semester ?? "");
            if (!string.IsNullOrEmpty(feeCategory))
                cmd.Parameters.AddWithValue("@FeeCategoryId", GetCategoryId(feeCategory, collegeName));

            using var da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            return dt;
        }

        private int GetCategoryId(string category, string collegeName)
        {
            int feeCategoryId = 0;
            using var con = new SqlConnection(_bgietConnection);
            con.Open();
            string sql = "SELECT FeeCategoryID FROM MasterFeeCategory WHERE FeeCategory=@Category AND CollegeName=@CollegeName";
            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@Category", category);
            cmd.Parameters.AddWithValue("@CollegeName", collegeName);
            var result = cmd.ExecuteScalar();
            if (result != null) feeCategoryId = Convert.ToInt32(result);
            return feeCategoryId;
        }


        private async Task<long> GetConcessionAmountAsync(string subHead, string idNo, string collegeName)
        {
            long concession = 0;

            await using var con = new SqlConnection(_bgietConnection);
            await con.OpenAsync();

            await using var cmd = new SqlCommand("GetConcessionDetalis", con)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 300
            };

            cmd.Parameters.AddWithValue("@CollegeName", collegeName);
            cmd.Parameters.AddWithValue("@IDNo", idNo);
            cmd.Parameters.AddWithValue("@SubHead", subHead);

            var result = await cmd.ExecuteScalarAsync();

            if (result != null && result != DBNull.Value)
            {
                concession = Convert.ToInt64(result);
                if (concession < 0) concession = -concession;
            }

            return concession;
        }
        private long BalanceHeadAmount(string subHead, string idNo, string collegeName)
        {
            long balance = 0;
            using var con = new SqlConnection(_bgietConnection);
            con.Open();

            using var cmd = new SqlCommand("GetStudentHeadAmount", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 200;
            cmd.Parameters.AddWithValue("@CollegeName", collegeName);
            cmd.Parameters.AddWithValue("@IDNo", idNo);
            cmd.Parameters.AddWithValue("@SubHead", subHead);

            using var da = new SqlDataAdapter(cmd);
            var ds = new DataSet();
            da.Fill(ds, "Credit");

            if (ds.Tables["Credit"].Rows.Count > 0)
            {
                balance = Convert.ToInt64(ds.Tables["Credit"].Rows[0]["Balance"]);
            }
            Console.WriteLine($"Proc Call => College={collegeName}, IDNo={idNo}, SubHead={subHead}, Balance={balance}");

            return balance;
        }

        [HttpPost]
        public async Task<IActionResult> Find(Ledger ledger)
        {
            if (ledger.IDNo == null || ledger.IDNo == 0)
            {
                ViewBag.Message = "Please enter ID No!";
                LoadBankNames();
                LoadInstallmentName();
                LoadDropdowns();
                LoadCompanies(ledger.CollegeName);

                return View("multipleadmission", new LedgerAdmissionViewModel
                {
                    Ledger = new Ledger
                    {
                        IDNo = ledger.IDNo,
                        OnAccountOf = "Fee",
                        ModeOfPayment = "Cash",
                        ChequeDraftDate = DateTime.Today.ToString("yyyy-MM-dd"),
                        Sex = ledger.Sex,
                        StudentName = ledger.StudentName,
                        FatherName = ledger.FatherName,
                        FeeCategory = ledger.FeeCategory,
                        Session=ledger.Session
                    }
                });
            }

            // 1️⃣ Fetch Admission details
            Admission admission = null;

            using (var conn = new SqlConnection(_bgietConnection))
            using (var cmd = new SqlCommand("GetStudentDetail", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IDNo", ledger.IDNo);

                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        admission = new Admission
                        {
                            IDNo = reader.GetInt64(reader.GetOrdinal("IDNo")),
                            CollegeName = reader["CollegeName"]?.ToString(),
                            StudentName = reader["StudentName"]?.ToString(),
                            FatherName = reader["FatherName"]?.ToString(),
                            MotherName = reader["MotherName"]?.ToString(),
                            Course = reader["Course"]?.ToString(),
                            Batch = reader["Batch"]?.ToString(),
                            Class = reader["Class"]?.ToString(),
                            ClassRollNo = reader["ClassRollNo"]?.ToString(),
                            UniRollNo = reader["UniRollNo"]?.ToString(),
                            PermanentAddress = reader["PermanentAddress"]?.ToString(),
                            Gender = reader["Sex"]?.ToString(),
                            FeeCategory = reader["FeeCategory"]?.ToString(),
                            Session = reader["Session"]?.ToString()
                        };
                    }
                }
            }

            // 2️⃣ Fetch FeeHistory from stored procedure
            var feeHistory = new List<Ledger>();
            using (var conn = new SqlConnection(_bgietConnection))
            using (var cmd = new SqlCommand("GetCreDebitDetails", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IDNo", ledger.IDNo);

                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        feeHistory.Add(new Ledger
                        {
                            DateEntry = reader["DateEntry"] as DateTime?,
                            Particulars = reader["Particulars"]?.ToString(),
                            LedgerName = reader["LedgerName"]?.ToString(),
                            Debit = reader["Debit"] != DBNull.Value ? Convert.ToInt32(reader["Debit"]) : (int?)null,
                            Credit = reader["Credit"] != DBNull.Value ? Convert.ToInt32(reader["Credit"]) : (int?)null
                        });
                    }
                }
            }

            // Sort descending (latest first)
            feeHistory = feeHistory.OrderByDescending(x => x.DateEntry).ToList();

            // 3️⃣ Prepare model
            var model = new LedgerAdmissionViewModel
            {
                Ledger = ledger ?? new Ledger(),
                Admission = admission ?? new Admission(),
                FeeHistory = feeHistory
            };

            model.Ledger.ReceiptNo = await CalcReceiptNo(
     admission?.CollegeName ?? ledger.CollegeName,
     ledger.LedgerName ?? "Fee",
     admission?.Session
 );

            model.Ledger.DateEntry = null;
            if (string.IsNullOrEmpty(model.Ledger.OnAccountOf))
                model.Ledger.OnAccountOf = "Fee";

            if (string.IsNullOrEmpty(model.Ledger.ModeOfPayment))
                model.Ledger.ModeOfPayment = "Cash";

            // 5️⃣ Load dropdowns
            LoadBankNames();
            LoadInstallmentName();
            LoadDropdowns();
            LoadCompanies(admission?.CollegeName ?? ledger.CollegeName);

            return View("multipleadmission", model);
        }

        private async Task<int> CalcReceiptNo(string collegeName, string ledgerName, string session)
        {
            int receiptNo = 0, receiptNo1 = 0;

            using (var conn = new SqlConnection(_bgietConnection))
            {
                await conn.OpenAsync();

                string sql = @"SELECT MAX(ReceiptNo) 
                       FROM Ledger 
                       WHERE CollegeName=@CollegeName 
                         AND LedgerName=@LedgerName 
                         AND Session=@Session 
                         AND Credit > 0";

                using (var cmd1 = new SqlCommand(sql, conn))
                using (var cmd2 = new SqlCommand(sql, conn))
                {
                    cmd1.Parameters.AddWithValue("@CollegeName", collegeName ?? (object)DBNull.Value);
                    cmd1.Parameters.AddWithValue("@LedgerName", ledgerName ?? (object)DBNull.Value);
                    cmd1.Parameters.AddWithValue("@Session", session ?? (object)DBNull.Value);

                    cmd2.Parameters.AddWithValue("@CollegeName", collegeName ?? (object)DBNull.Value);
                    cmd2.Parameters.AddWithValue("@LedgerName", ledgerName ?? (object)DBNull.Value);
                    cmd2.Parameters.AddWithValue("@Session", session ?? (object)DBNull.Value);

                    var r1 = await cmd1.ExecuteScalarAsync();
                    var r2 = await cmd2.ExecuteScalarAsync();

                    receiptNo = (r1 == DBNull.Value || r1 == null) ? 0 : Convert.ToInt32(r1);
                    receiptNo1 = (r2 == DBNull.Value || r2 == null) ? 0 : Convert.ToInt32(r2);
                }
            }

            // VB.NET jaisa logic
            if (receiptNo > receiptNo1)
                return receiptNo + 1;
            else
                return receiptNo1 + 1;
        }

        private void LoadDropdowns()
        {
            ViewBag.Companies = _context.MasterCoursesnew
                .Select(c => c.Companies)
                .Distinct()
                .Select(name => new SelectListItem { Value = name, Text = name })
                .ToList();

            ViewBag.CollegeName = _bgietContext.MasterCollege
               .Select(c => c.CollegeName)
               .Distinct()
               .Select(name => new SelectListItem { Value = name, Text = name })
               .ToList();
            ViewBag.Semester = _context.MasterSemester
                .Select(c => c.Semester)
                .Distinct()
                .Select(name => new SelectListItem { Value = name, Text = name })
                .ToList();

            ViewBag.subhead = _context.MasterHeads
                .Select(c => c.Head)
                .Distinct()
                .Select(name => new SelectListItem { Value = name, Text = name })
                .ToList();
            ViewBag.feecategory = _context.MasterFeeCategory
                .Select(c => c.FeeCategory)
                .Distinct()
                .Select(name => new SelectListItem { Value = name, Text = name })
                .ToList();

            ViewBag.Courses = _context.MasterCourses
                .Select(c => c.Course)
                .Distinct()
                .Select(course => new SelectListItem { Value = course, Text = course })
                .ToList();

            ViewBag.Session = _context.MasterSession
                .Select(c => c.Session)
                .Distinct()
                .Select(session => new SelectListItem { Value = session, Text = session })
                .ToList();

            ViewBag.Qualification = _context.MasterStudentCourses
                .Select(c => c.Course)
                .Distinct()
                .Select(qualification => new SelectListItem { Value = qualification, Text = qualification })
                .ToList();
            ViewBag.Batch = _context.MasterTrainingBatch
                .Select(c => c.TrainingBatch)
                .Distinct()
                .Select(TrainingBatch => new SelectListItem { Value = TrainingBatch, Text = TrainingBatch })
                .ToList();
            // TrainingType
            ViewBag.TrainingBatch = _context.Admissions
      .Where(x => x.TrainingBatch != null &&
                  x.TrainingBatch.Trim() != "" &&
                  x.TrainingBatch != "0" &&
                  x.TrainingBatch != "Select")
      .Select(x => new
      {
          NormalizedBatch =
              x.TrainingBatch.Contains("Month") ?
                  x.TrainingBatch.Substring(0, x.TrainingBatch.IndexOf("Month")) + "Months" :
              x.TrainingBatch.Contains("months") ?
                  x.TrainingBatch.Substring(0, x.TrainingBatch.IndexOf("months")) + "Months" :
              x.TrainingBatch.Contains("month") ?
                  x.TrainingBatch.Substring(0, x.TrainingBatch.IndexOf("month")) + "Months" :
                  x.TrainingBatch
      })
      .Distinct()
      .OrderBy(x => x.NormalizedBatch)
      .Select(x => new SelectListItem
      {
          Text = x.NormalizedBatch,
          Value = x.NormalizedBatch
      })
      .ToList();

            ViewBag.Installments = _context.MasterInstallment
       .Select(i => new SelectListItem
       {
           Value = i.InstallmentName,
           Text = i.InstallmentName
       })
       .ToList();
        }





















        public IActionResult MultipleAdmission()
        {
            var model = new LedgerAdmissionViewModel
            {
                Ledger = new Ledger
                {
                    OnAccountOf = "Training Fee",
                    ModeOfPayment = "Cash",
                    ChequeDraftDate = DateTime.Today.ToString("yyyy-MM-dd")
                },
                // Ensure FeeHeadDto is initialized
                FeeHeadDto = new List<FeeHeadDto>()
            };

            // Load dropdowns
            LoadInstallmentName();
            LoadBankNames();
            LoadDropdowns();

            // Handle TempData
            if (TempData["Saved"] != null && TempData["Saved"].ToString() == "true" &&
                TempData["TransactionID"] != null)
            {
                ViewBag.ShowReport = true;
                ViewBag.TransactionID = TempData["TransactionID"].ToString();
            }
            else
            {
                ViewBag.ShowReport = false;
            }

            // Load companies
            var companies = _context.MasterCoursesnew
                .Select(c => c.Companies)
                .Distinct()
                .Select(name => new SelectListItem
                {
                    Value = name,
                    Text = name
                })
                .ToList();

            ViewBag.Companies = companies;

            return View(model);
        }


        private void LoadCompanies(string selectedCompany = null)
        {
            var companies = _context.MasterCoursesnew
                .Select(c => c.Companies)
                .Distinct()
                .ToList();

            ViewBag.Companies = companies
                .Select(name => new SelectListItem
                {
                    Value = name,
                    Text = name,
                    Selected = (name == selectedCompany)   // <- yahan selected set hoga
                })
                .ToList();
        }


        [HttpPost]
        public IActionResult multipleadmission(LedgerAdmissionViewModel input)
        {
            return View();
        }

        public void LoadInstallmentName()
        {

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

        private long GeneratePositiveRandomTransactionId()
        {
            Random random = new Random();
            byte[] buffer = new byte[8];
            random.NextBytes(buffer);
            long id = BitConverter.ToInt64(buffer, 0);
            return Math.Abs(id);
        }


        public IActionResult Success()
        {
            return View();
        }

        [HttpPost]
        public JsonResult AddSession([FromBody] SessionModel model)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(model.SessionName))
                {
                    // Check if session already exists
                    bool exists = _context.MasterSession
                                         .Any(s => s.Session == model.SessionName);

                    if (exists)
                    {
                        return Json(new { success = false, message = "Session already exists" });
                    }

                    // Add new session
                    var newSession = new MasterSession
                    {
                        Session = model.SessionName
                    };

                    _context.MasterSession.Add(newSession);
                    _context.SaveChanges();

                    return Json(new { success = true, message = "Session added successfully" });
                }
                return Json(new { success = false, message = "Session name cannot be empty" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error occurred: {ex.Message}" });
            }
        }
        [HttpPost]
        public JsonResult multipleSubhaed([FromBody] SessionModel model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.Comapnayname) || string.IsNullOrWhiteSpace(model.SubHead))
                {
                    return Json(new { success = false, message = "CollegeName and Head cannot be empty" });
                }

                // Check if Head already exists for this College
                bool exists = _context.MasterHeads
                                     .Any(s => s.CollegeName == model.Comapnayname && s.Head == model.SubHead);

                if (exists)
                {
                    return Json(new { success = false, message = "Head already exists for this CollegeName" });
                }

                int newId;

                // Check if this College already exists
                var existingCollege = _context.MasterHeads
                                              .FirstOrDefault(s => s.CollegeName == model.Comapnayname);

                if (existingCollege != null)
                {
                    // Reuse the same ID for new Head of the same College
                    newId = existingCollege.ID;
                }
                else
                {
                    // Assign a new ID (last ID + 1)
                    int lastId = _context.MasterHeads
                                         .OrderByDescending(x => x.ID)
                                         .Select(x => x.ID)
                                         .FirstOrDefault();

                    newId = lastId + 1;
                }

                // Create new MasterHead entry
                var newsubhead = new MasterHeads
                {
                    Head = model.Comapnayname, 
                    CollegeName  = model.SubHead,         
                    ID = newId                      
                };

                _context.MasterHeads.Add(newsubhead);
                _context.SaveChanges();

                return Json(new { success = true, message = "SubHead added successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error occurred: {ex.Message}" });
            }
        }


        [HttpGet]
        public JsonResult GetSubHeads(string collegeName)
        {
            var subheads = _context.MasterHeads
                .Where(m => m.CollegeName == collegeName)
                .Select(m => new { head = m.Head })
                .ToList();

            return Json(subheads);
        }


        [HttpPost]
        public JsonResult multipleCompanyname([FromBody] SessionModel model)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(model.Comapnayname))
                {
                  
                    bool exists = _context.MasterCompanies
                                         .Any(s => s.CompanyName == model.Comapnayname);

                    if (exists)
                    {
                        return Json(new { success = false, message = "Comapnayname already exists" });
                    }

                    
                    var newCompanyName = new MasterCompany
                    {
                        CompanyName = model.Comapnayname
                    };

                    _context.MasterCompanies.Add(newCompanyName);
                    _context.SaveChanges();

                    return Json(new { success = true, message = "Comapnayname added successfully" });
                }
                return Json(new { success = false, message = "Comapnayname  cannot be empty" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error occurred: {ex.Message}" });
            }
        }
    }



    public class DebitHeadModel
    {
        public string SubHead { get; set; }
        public long Debit { get; set; }
    }
}
