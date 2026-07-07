using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Logging;
using ThinknextSoft.Dbcontext;
using ThinknextSoft.Models;
using ThinknextSoft.Services;

namespace ThinknextSoft.Controllers
{
    [DynamicAuthorize]
    public class AdmissionController : Controller
    {
        private readonly AppDbcontext _context;

        public AdmissionController(AppDbcontext context)
        {
            _context = context;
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

       
        public IActionResult pendingstudents()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddINSTALLMENT([FromBody] MasterInstallment model)
        {
            if (string.IsNullOrWhiteSpace(model.InstallmentName))
                return Json(new { success = false, message = "Installment name required." });

            try
            {
                //  Duplicate check (case-insensitive)
                bool exists = _context.MasterInstallment
                    .Any(x => x.InstallmentName.ToLower() == model.InstallmentName.ToLower());

                if (exists)
                {
                    return Json(new { success = false, message = "This installment name already exists." });
                }

                //  Add new record
                _context.MasterInstallment.Add(model);
                _context.SaveChanges();

                return Json(new { success = true, message = "Installment added successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult AddCourse([FromBody] MasterCourses model)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(model.Course))
                {
                    bool exists = _context.MasterCourses
                        .FromSqlRaw("SELECT * FROM MasterCourses")
                        .Any(s => s.Course == model.Course);

                    if (exists)
                        return Json(new { success = false, message = "Course already exists" });

                    //  Dummy data for all NOT NULL columns
                    string semester = "N/A";
                    string collegeName = "Default College";
                    string batch = "Default Batch";
                    int semesterId = 0; // default numeric value (since ID likely int)

                    // Insert with all NOT NULL columns
                    _context.Database.ExecuteSqlRaw(
                        @"INSERT INTO MasterCourses 
                  (Course, Semester, CollegeName, Batch, SemesterID)
                  VALUES ({0}, {1}, {2}, {3}, {4})",
                        model.Course, semester, collegeName, batch, semesterId);

                    return Json(new { success = true, message = "Course added successfully" });
                }

                return Json(new { success = false, message = "Course name cannot be empty" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error occurred: {ex.Message}" });
            }
        }




        //[HttpPost]
        //public async Task<IActionResult> AdmissionForm(Admission model, Ledger modelledger, string command)
        //{
        //    // Load dropdown values
        //    LoadDropdowns();

        //    // Get current user's role from session
        //    string userRole = HttpContext.Session.GetString("UserRole") ?? "";


        //    // ======================= FIND BUTTON =======================
        //    if (command == "Find")
        //    {
        //        var admission = _context.Admissions.FirstOrDefault(a => a.IDNo == model.IDNo);
        //        if (admission != null)
        //        {
        //            // Fill Admission fields
        //            model.Session = admission.Session;
        //            model.CollegeName = admission.CollegeName;
        //            model.CorrespondanceAddress = admission.CorrespondanceAddress;
        //            model.Qualification = admission.Qualification;
        //            model.Course = admission.Course;
        //            model.GroupName = admission.GroupName;
        //            model.AdmissionDate = admission.AdmissionDate;
        //            model.Batch = admission.Batch;
        //            model.StudentName = admission.StudentName;
        //            model.FatherName = admission.FatherName;
        //            model.FatherMobileNo = admission.FatherMobileNo;
        //            model.TrainingBatch = admission.TrainingBatch;
        //            model.Gender = admission.Gender;
        //            model.EmailID = admission.EmailID;
        //            model.StudentMobileNo = admission.StudentMobileNo;
        //            model.MotherMobileNo = admission.MotherMobileNo;
        //            model.StudentStatus = admission.StudentStatus;

        //            // Ledger data
        //            var ledger = _context.Ledger.FirstOrDefault(l => l.IDNo == model.IDNo && l.TransactionType == "Debit");
        //            bool hasReceipt = _context.Ledger.Any(l => l.IDNo == model.IDNo && l.TransactionType == "Credit");

        //            if (ledger != null)
        //            {
        //                var installmentNames = ledger.InstallmentName?.Split(',') ?? new string[] { };
        //                var paidAmounts = ledger.InstallmentPaid?.Split(',') ?? new string[] { };
        //                var dueDates = ledger.NextDateInstallment?.Split(',') ?? new string[] { };

        //                List<InstallmentViewModel> installments = new List<InstallmentViewModel>();
        //                int count = Math.Max(installmentNames.Length, Math.Max(paidAmounts.Length, dueDates.Length));

        //                for (int i = 0; i < count; i++)
        //                {
        //                    installments.Add(new InstallmentViewModel
        //                    {
        //                        InstallmentName = i < installmentNames.Length ? installmentNames[i].Trim() : "",
        //                        InstallmentPaid = i < paidAmounts.Length ? paidAmounts[i].Trim() : "",
        //                        NextDateInstallment = i < dueDates.Length ? dueDates[i].Trim() : ""
        //                    });
        //                }

        //                ViewBag.InstallmentsList = installments;
        //                ViewBag.DebitAmount = ledger.Debit;
        //            }
        //            else
        //            {
        //                ViewBag.InstallmentsList = new List<InstallmentViewModel>();
        //                ViewBag.DebitAmount = 0;
        //            }

        //            //  Add this: check for receipt and pass flag to View
        //            ViewBag.HasReceipt = hasReceipt;
        //            ViewBag.UserRole = HttpContext.Session.GetString("UserRole") ?? "";



        //            ViewBag.Message = "Student record found successfully.";
        //        }
        //        else
        //        {
        //            ViewBag.Message = "No record found for this ID.";
        //            ViewBag.DebitAmount = 0;
        //            ViewBag.Installments = new List<string>();
        //            ViewBag.PaidAmounts = new List<string>();
        //            ViewBag.DueDates = new List<string>();
        //        }
        //        ViewBag.UserRole = HttpContext.Session.GetString("UserRole") ?? "";

        //        return View(model);
        //    }

        //    // ======================= SAVE BUTTON =======================
        //    if (command == "Save")
        //    {

        //        if (userRole == "Editor")
        //        {
        //            TempData["Error"] = "You are not authorized to add new admissions.";
        //            return RedirectToAction("AdmissionForm");
        //        }

        //        if (ModelState.IsValid)
        //        {
        //            var admission = _context.Admissions.FirstOrDefault(a => a.IDNo == model.IDNo);

        //            if (admission != null)
        //            {
        //                // Update existing admission
        //                admission.Session = model.Session ?? "";
        //                admission.CollegeName = model.CollegeName ?? "";
        //                admission.CorrespondanceAddress = model.CorrespondanceAddress ?? "";
        //                admission.Qualification = model.Qualification ?? "";
        //                admission.Course = model.Course ?? "";
        //                admission.GroupName = model.GroupName ?? "";
        //                admission.AdmissionDate = model.AdmissionDate;
        //                admission.Batch = model.Batch ?? "";
        //                admission.StudentName = model.StudentName ?? "";
        //                admission.FatherName = model.FatherName ?? "";
        //                admission.FatherMobileNo = model.FatherMobileNo ?? "";
        //                admission.Gender = model.Gender ?? "";
        //                admission.EmailID = model.EmailID ?? "";
        //                admission.StudentMobileNo = model.StudentMobileNo ?? "";
        //                admission.TrainingBatch = model.TrainingBatch ?? "";
        //                admission.Semester = model.Semester ?? "";
        //                admission.MotherMobileNo = model.MotherMobileNo ?? "";
        //                admission.StudentStatus = model.StudentStatus ?? "";

        //                // Image Handling
        //                if (Request.Form.ContainsKey("CapturedImage") && !string.IsNullOrEmpty(Request.Form["CapturedImage"]))
        //                {
        //                    string base64Image = Request.Form["CapturedImage"];
        //                    if (base64Image.Contains(",")) base64Image = base64Image.Split(',')[1];
        //                    admission.Image = Convert.FromBase64String(base64Image);
        //                }
        //                else if (model.ImageFile != null && model.ImageFile.Length > 0)
        //                {
        //                    using (var ms = new MemoryStream())
        //                    {
        //                        model.ImageFile.CopyTo(ms);
        //                        admission.Image = ms.ToArray();
        //                    }
        //                }
        //            }
        //            else
        //            {
        //                // Add new admission
        //                admission = new Admission
        //                {
        //                    IDNo = model.IDNo,
        //                    Session = model.Session ?? "",
        //                    CollegeName = model.CollegeName ?? "",
        //                    CorrespondanceAddress = model.CorrespondanceAddress ?? "",
        //                    Qualification = model.Qualification ?? "",
        //                    Course = model.Course ?? "",
        //                    GroupName = model.GroupName ?? "",
        //                    AdmissionDate = model.AdmissionDate,
        //                    Batch = model.Batch ?? "",
        //                    StudentName = model.StudentName ?? "",
        //                    FatherName = model.FatherName ?? "",
        //                    FatherMobileNo = model.FatherMobileNo ?? "",
        //                    Gender = model.Gender ?? "",
        //                    EmailID = model.EmailID ?? "",
        //                    StudentMobileNo = model.StudentMobileNo ?? "",
        //                    TrainingBatch = model.TrainingBatch ?? "",
        //                    Semester = model.Semester ?? "",
        //                    MotherMobileNo = model.MotherMobileNo ?? "",
        //                    StudentStatus = model.StudentStatus ?? ""
        //                };

        //                // Image Handling
        //                if (Request.Form.ContainsKey("CapturedImage") && !string.IsNullOrEmpty(Request.Form["CapturedImage"]))
        //                {
        //                    string base64Image = Request.Form["CapturedImage"];
        //                    if (base64Image.Contains(",")) base64Image = base64Image.Split(',')[1];
        //                    admission.Image = Convert.FromBase64String(base64Image);
        //                }
        //                else if (model.ImageFile != null && model.ImageFile.Length > 0)
        //                {
        //                    using (var ms = new MemoryStream())
        //                    {
        //                        model.ImageFile.CopyTo(ms);
        //                        admission.Image = ms.ToArray();
        //                    }
        //                }

        //                _context.Admissions.Add(admission);
        //            }

        //            // Ledger Handling
        //            var installmentNames = Request.Form["InstallmentName"].ToList();
        //            var paidAmounts = Request.Form["PaidAmount"].ToList();
        //            var dueDates = Request.Form["DueNextDate"].ToList();

        //            string allInstallments = string.Join(",", installmentNames);
        //            string allPaidAmounts = string.Join(",", paidAmounts);
        //            string allDueDates = string.Join(",", dueDates);

        //            decimal ledgerDebitAmount = 0;
        //            if (Request.Form.ContainsKey("txtDebit"))
        //            {
        //                decimal.TryParse(Request.Form["txtDebit"], out ledgerDebitAmount);
        //            }

        //            var ledger = _context.Ledger.FirstOrDefault(l => l.IDNo == model.IDNo && l.TransactionType == "Debit");

        //            if (ledger != null)
        //            {
        //                ledger.CollegeName = model.CollegeName;
        //                ledger.DateEntry = DateTime.Now;
        //                ledger.StudentName = model.StudentName;
        //                ledger.FatherName = model.FatherName;
        //                ledger.Course = model.Course;
        //                ledger.Semester = model.TrainingBatch;
        //                ledger.Session = model.Session;
        //                ledger.Debit = (int)ledgerDebitAmount;
        //                ledger.InstallmentName = allInstallments;
        //                ledger.InstallmentPaid = allPaidAmounts;
        //                ledger.NextDateInstallment = allDueDates;
        //                ledger.LedgerName = "Fee";
        //                ledger.Particulars = "Training Fee";
        //            }
        //            else
        //            {
        //                long lastTransactionId = (_context.Ledger
        //                    .Where(x => x.TransactionID >= 10000 && x.TransactionID <= 99999)
        //                    .Select(x => (long?)x.TransactionID)
        //                    .Max() ?? 10000) + 1;

        //                ledger = new Ledger
        //                {
        //                    CollegeName = model.CollegeName,
        //                    DateEntry = DateTime.Now,
        //                    IDNo = model.IDNo,
        //                    StudentName = model.StudentName,
        //                    FatherName = model.FatherName,
        //                    Course = model.Course,
        //                    Semester = model.TrainingBatch,
        //                    Session = model.Session,
        //                    TransactionID = lastTransactionId,
        //                    TransactionType = "Debit",
        //                    FeeCategory = "General",
        //                    ReceiptType = "Single",
        //                    Debit = (int)ledgerDebitAmount,
        //                    InstallmentName = allInstallments,
        //                    InstallmentPaid = allPaidAmounts,
        //                    NextDateInstallment = allDueDates,
        //                    LedgerName = "Fee",
        //                    Particulars = "Training Fee"
        //                };

        //                _context.Ledger.Add(ledger);
        //            }

        //            _context.SaveChanges();

        //            // Optional SMS Sending
        //            string smsMessage = $"Dear {model.StudentName},\nYour fee of Rs.{ledgerDebitAmount} has been debited.\nInstallments: {allInstallments}.\nThank you.";
        //            var smsService = HttpContext.RequestServices.GetRequiredService<SmsService>();
        //            await smsService.SendSmsAsync(model.StudentMobileNo, smsMessage);

        //            TempData["Message"] = "Record saved successfully!";
        //            return RedirectToAction("AdmissionForm");
        //        }

        //        return View(model);
        //    }

        //    // ======================= UPDATE BUTTON =======================
        //    else if (command == "Update")
        //    {
        //        if (ModelState.IsValid)
        //        {
        //            var admission = _context.Admissions.FirstOrDefault(a => a.IDNo == model.IDNo);
        //            if (admission != null)
        //            {
        //               // admission.CollegeName = model.CollegeName ?? "";
        //                admission.CorrespondanceAddress = model.CorrespondanceAddress ?? "";
        //                admission.Qualification = model.Qualification ?? "";
        //                admission.GroupName = model.GroupName ?? "";
        //                admission.AdmissionDate = model.AdmissionDate;
        //                admission.Batch = model.Batch ?? "";
        //               // admission.FatherMobileNo = model.FatherMobileNo ?? "";
        //                admission.Gender = model.Gender ?? "";
        //                admission.EmailID = model.EmailID ?? "";
        //              //  admission.Semester = model.Semester ?? "";
        //                admission.MotherMobileNo = model.MotherMobileNo ?? "";
        //                admission.StudentStatus = model.StudentStatus ?? "";

        //                // Image update
        //                if (Request.Form.ContainsKey("CapturedImage") && !string.IsNullOrEmpty(Request.Form["CapturedImage"]))
        //                {
        //                    string base64Image = Request.Form["CapturedImage"];
        //                    if (base64Image.Contains(",")) base64Image = base64Image.Split(',')[1];
        //                    admission.Image = Convert.FromBase64String(base64Image);
        //                }
        //                else if (model.ImageFile != null && model.ImageFile.Length > 0)
        //                {
        //                    using (var ms = new MemoryStream())
        //                    {
        //                        model.ImageFile.CopyTo(ms);
        //                        admission.Image = ms.ToArray();
        //                    }
        //                }

        //                // Ledger update
        //                var ledger = _context.Ledger.FirstOrDefault(l => l.IDNo == model.IDNo && l.TransactionType == "Debit");
        //                if (ledger != null)
        //                {
        //                 //   ledger.CollegeName = model.CollegeName;
        //                    ledger.DateEntry = DateTime.Now;
        //                    ledger.LedgerName = "Fee";
        //                    ledger.Particulars = "Training Fee";
        //                }

        //                await _context.SaveChangesAsync();

        //                TempData["Message"] = "Record updated successfully!";
        //                return RedirectToAction("AdmissionForm");
        //            }

        //            TempData["Error"] = "Record not found for update!";
        //        }

        //        return View(model);
        //    }

        //    return View(model);
        //}
        [HttpPost]
        public async Task<IActionResult> AdmissionForm(Admission model, Ledger modelledger, string command)
        {
            LoadDropdowns();
            string userRole = HttpContext.Session.GetString("UserRole") ?? "";
            var userId = HttpContext.Session.GetInt32("UserId");
            ViewBag.RecordFound = (command == "Update");
            // ======================= FIND =======================
            if (command == "Find")
            {
                var admission = await _context.Admissions
                    .FirstOrDefaultAsync(a => a.IDNo == model.IDNo);

                if (admission != null)
                {
                    //model = admission;
                    model.StudentStatus = admission.StudentStatus;
                    model.TrainingMode = admission.TrainingMode;
                    model.Status = admission.Status;
                    model.TrainingBatch = admission.TrainingBatch;

                    model.StudentName = admission.StudentName;
                    model.FatherName = admission.FatherName;
                    model.StudentMobileNo = admission.StudentMobileNo;
                    model.FatherMobileNo = admission.FatherMobileNo;
                    model.EmailID = admission.EmailID;
                    model.Gender = admission.Gender;
                    model.Qualification = admission.Qualification;
                    model.CorrespondanceAddress = admission.CorrespondanceAddress;
                    model.Course = admission.Course;
                    model.CollegeName = admission.CollegeName;
                    model.Session = admission.Session;
                    model.IDNo = admission.IDNo;
                    // Get all debit ledger rows
                    var ledgerRows = await _context.Ledger
                        .Where(l => l.IDNo == model.IDNo && l.TransactionType == "Debit")
                        .ToListAsync();
                    decimal totalDebit = ledgerRows.Sum(x => x.Debit ?? 0);
                    model.Debit = totalDebit;
                    bool hasReceipt = await _context.Ledger
                        .AnyAsync(l => l.IDNo == model.IDNo && l.TransactionType == "Credit");

                    List<InstallmentViewModel> installments = ledgerRows.Select(l => new InstallmentViewModel
                    {
                        InstallmentName = l.InstallmentName,
                        InstallmentPaid = l.Debit.ToString(),
                        NextDateInstallment = l.NextDateInstallment
                    }).ToList();

                    ViewBag.InstallmentsList = installments;
                    ViewBag.DebitAmount = installments.Sum(x => decimal.TryParse(x.InstallmentPaid, out var val) ? val : 0);
                    ViewBag.HasReceipt = hasReceipt;
                    ViewBag.UserRole = userRole;
                    ViewBag.Message = "Student record found successfully.";
                    ViewBag.RecordFound = true;
                }
                else
                {
                    ViewBag.Message = "No record found for this ID.";
                    ViewBag.DebitAmount = 0;
                    ViewBag.InstallmentsList = new List<InstallmentViewModel>();
                    ViewBag.RecordFound = false;
                }

                return View(model);
            }

            // ======================= SAVE / UPDATE =======================
            if (command == "Save" || command == "Update")
            {
                // ======================= EDITOR ROLE =======================
                if (userRole == "Editor")
                {
                    if (command == "Save")
                    {
                        TempData["Error"] = "Editor is not allowed to add new admissions.";
                        return RedirectToAction("AdmissionForm");
                    }

                    if (command == "Update")
                    {
                        var admission = await _context.Admissions.FirstOrDefaultAsync(a => a.IDNo == model.IDNo);
                        if (admission == null)
                        {
                            TempData["Error"] = "Record not found.";
                            return RedirectToAction("AdmissionForm");
                        }

                        // Editor allowed fields only
                        admission.CorrespondanceAddress = model.CorrespondanceAddress;
                        admission.EmailID = model.EmailID;
                        admission.Gender = model.Gender;

                        // Image update allowed
                        if (!string.IsNullOrEmpty(Request.Form["CapturedImage"]))
                        {
                            string base64Image = Request.Form["CapturedImage"];
                            if (base64Image.Contains(",")) base64Image = base64Image.Split(',')[1];
                            byte[] imageBytes = Convert.FromBase64String(base64Image);

                            string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
                            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                            string uniqueFileName = $"ID_{model.IDNo}_{DateTime.Now:yyyyMMddHHmmss}.png";
                            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                            await System.IO.File.WriteAllBytesAsync(filePath, imageBytes);
                            admission.Image = System.Text.Encoding.UTF8.GetBytes(uniqueFileName);
                        }

                        try
                        {
                            await _context.SaveChangesAsync();
                            TempData["Message"] = "Editor: Only allowed fields updated.";
                        }
                        catch (DbUpdateConcurrencyException)
                        {
                            TempData["Error"] = "Record has been modified by another user. Please refresh and try again.";
                        }

                        return RedirectToAction("AdmissionForm");
                    }
                }

                // ======================= SUPERVISOR ROLE =======================
                if (userRole == "Supervisor" && command == "Update")
                {
                    TempData["Error"] = "Supervisor is not allowed to update admissions.";
                    return RedirectToAction("AdmissionForm");
                }

                // ======================= MODEL VALIDATION =======================
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                // ======================= SAVE / UPDATE LOGIC =======================
                var admission2 = await _context.Admissions.FirstOrDefaultAsync(a => a.IDNo == model.IDNo);
                bool isNew = false;

                if (admission2 == null)
                {
                    isNew = true;
                    admission2 = new Admission { IDNo = model.IDNo };
                    _context.Admissions.Add(admission2);
                }

                // Only Admin or new record for Supervisor
                if (userRole == "Supervisor" && !isNew)
                {
                    TempData["Error"] = "Supervisor cannot update existing records.";
                    return RedirectToAction("AdmissionForm");
                }

                // Save all fields
                if (model.TrainingMode == "NA")
                {
                    model.Status = "NA";
                    admission2.TrainingMode = null;
                }
                else
                {
                    admission2.TrainingMode = model.TrainingMode ?? "";
                }
                admission2.Session = model.Session ?? "";
                admission2.CollegeName = model.CollegeName ?? "";
                admission2.CorrespondanceAddress = model.CorrespondanceAddress ?? "";
                admission2.Qualification = model.Qualification ?? "";
                admission2.Course = model.Course ?? "";
                admission2.GroupName = model.GroupName ?? ""; admission2.UserID = userId.HasValue ? userId.Value.ToString() : "";
                admission2.AdmissionDate = model.AdmissionDate;
                admission2.Batch = model.Batch ?? "";
                admission2.StudentName = model.StudentName ?? "";
                admission2.FatherName = model.FatherName ?? "";
                admission2.FatherMobileNo = model.FatherMobileNo ?? "";
                admission2.Gender = model.Gender ?? "";
                admission2.EmailID = model.EmailID ?? "";
                admission2.StudentMobileNo = model.StudentMobileNo ?? "";
                admission2.TrainingBatch = model.TrainingBatch ?? "";
                admission2.Semester = model.Semester ?? "";
                admission2.MotherMobileNo = model.MotherMobileNo ?? "";
                admission2.StudentStatus = model.StudentStatus ?? "";
                admission2.Status = model.Status;

                // IMAGE SAVE
                if (!string.IsNullOrEmpty(Request.Form["CapturedImage"]))
                {
                    string base64Image = Request.Form["CapturedImage"];
                    if (base64Image.Contains(",")) base64Image = base64Image.Split(',')[1];
                    byte[] imageBytes = Convert.FromBase64String(base64Image);

                    string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
                    if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = $"ID_{model.IDNo}_{DateTime.Now:yyyyMMddHHmmss}.png";
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    await System.IO.File.WriteAllBytesAsync(filePath, imageBytes);
                    admission2.Image = System.Text.Encoding.UTF8.GetBytes(uniqueFileName);
                }

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    TempData["Error"] = "Record has been modified by another user. Please refresh and try again.";
                    return RedirectToAction("AdmissionForm");
                }

                // ======================= LEDGER SAVE (Admin Only) =======================
                //if (userRole != "Supervisor") // Only Admin or Editor allowed
                if (userRole == "Admin" || userRole == "Supervisor")
                {
                    
                    var installmentNames = Request.Form["InstallmentName"].ToList();
                    var paidAmounts = Request.Form["PaidAmount"].ToList();
                    var dueDates = Request.Form["DueNextDate"].ToList();

                    decimal ledgerDebitAmount = 0;
                    decimal.TryParse(Request.Form["txtDebit"], out ledgerDebitAmount);

                    decimal totalInstallments = paidAmounts.Sum(x => decimal.TryParse(x, out var val) ? val : 0);
                    if (totalInstallments != ledgerDebitAmount)
                    {
                        TempData["Error"] = "Debit amount does not equal total of all installment amounts!";
                        return RedirectToAction("AdmissionForm");
                    }

                    // Remove previous debits
                    var oldLedgers = _context.Ledger.Where(l => l.IDNo == model.IDNo && l.TransactionType == "Debit").ToList();
                    if (oldLedgers.Any())
                    {
                        _context.Ledger.RemoveRange(oldLedgers);
                        await _context.SaveChangesAsync();
                    }

                    long maxID = _context.Ledger.Select(x => (long?)x.TransactionID).Max() ?? 10000;
                    for (int i = 0; i < installmentNames.Count; i++)
                    {
                        maxID++;
                        var ledgerRow = new Ledger
                        {
                            UserID =  userId.HasValue ? userId.Value.ToString() : "",
                            CollegeName = model.CollegeName,
                            DateEntry = DateTime.Now,
                            IDNo = model.IDNo,
                            StudentName = model.StudentName,
                            FatherName = model.FatherName,
                            Course = model.Course,
                            Semester = model.TrainingBatch,
                            Session = model.Session,
                            TransactionID = maxID,
                            TransactionType = "Debit",
                            FeeCategory = "General",
                            ReceiptType = "Single",
                            Debit = string.IsNullOrEmpty(paidAmounts[i]) ? 0 : Convert.ToInt32(paidAmounts[i]),
                            InstallmentName = installmentNames[i],
                            NextDateInstallment = dueDates[i],
                            LedgerName = "Fee",
                            Particulars = "Training Fee"
                        };
                        _context.Ledger.Add(ledgerRow);
                    }

                    await _context.SaveChangesAsync();
                }

                TempData["Message"] = isNew ? "Admission added successfully!" : "Admission updated successfully!";
                return RedirectToAction("AdmissionForm");
            }

            return View(model);
        }


        //[HttpPost]
        //public async Task<IActionResult> AdmissionForm(Admission model, Ledger modelledger, string command)
        //{
        //    LoadDropdowns();
        //    string userRole = HttpContext.Session.GetString("UserRole") ?? "";
        //    Console.WriteLine("userRole", userRole);
        //    // ======================= FIND =======================
        //    if (command == "Find")
        //    {
        //        var admission = await _context.Admissions
        //            .FirstOrDefaultAsync(a => a.IDNo == model.IDNo);

        //        if (admission != null)
        //        {
        //            // Copy values to model
        //            model = admission;

        //            // Get all debit ledger rows for this student
        //            var ledgerRows = await _context.Ledger
        //                .Where(l => l.IDNo == model.IDNo && l.TransactionType == "Debit")
        //                .ToListAsync();

        //            // Check if any credit receipts exist
        //            bool hasReceipt = await _context.Ledger
        //                .AnyAsync(l => l.IDNo == model.IDNo && l.TransactionType == "Credit");

        //            // Prepare Installments
        //            List<InstallmentViewModel> installments = new();
        //            foreach (var l in ledgerRows)
        //            {
        //                installments.Add(new InstallmentViewModel
        //                {
        //                    InstallmentName = l.InstallmentName,
        //                    InstallmentPaid = l.Debit.ToString(),
        //                    NextDateInstallment = l.NextDateInstallment
        //                });
        //            }

        //            ViewBag.InstallmentsList = installments;
        //            ViewBag.DebitAmount = installments.Sum(x => decimal.TryParse(x.InstallmentPaid, out var val) ? val : 0);
        //            ViewBag.HasReceipt = hasReceipt;
        //            ViewBag.UserRole = userRole;
        //            ViewBag.Message = "Student record found successfully.";
        //        }
        //        else
        //        {
        //            ViewBag.Message = "No record found for this ID.";
        //            ViewBag.DebitAmount = 0;
        //            ViewBag.InstallmentsList = new List<InstallmentViewModel>();
        //        }

        //        return View(model);
        //    }

        //    // ======================= SAVE / UPDATE =======================
        //    if (command == "Save" || command == "Update")
        //    {
        //        if (userRole == "Editor")
        //        {
        //            TempData["Error"] = "You are not authorized to add/update admissions.";
        //            return RedirectToAction("AdmissionForm");
        //        }

        //        if (!ModelState.IsValid)
        //        {
        //            return View(model);
        //        }

        //        var admission = await _context.Admissions.FirstOrDefaultAsync(a => a.IDNo == model.IDNo);
        //        bool isNew = false;
        //        if (admission == null)
        //        {
        //            isNew = true;
        //            admission = new Admission { IDNo = model.IDNo };
        //            _context.Admissions.Add(admission);
        //        }

        //        // Update admission fields
        //        admission.Session = model.Session ?? "";
        //        admission.CollegeName = model.CollegeName ?? "";
        //        admission.CorrespondanceAddress = model.CorrespondanceAddress ?? "";
        //        admission.Qualification = model.Qualification ?? "";
        //        admission.Course = model.Course ?? "";
        //        admission.GroupName = model.GroupName ?? "";
        //        admission.AdmissionDate = model.AdmissionDate;
        //        admission.Batch = model.Batch ?? "";
        //        admission.StudentName = model.StudentName ?? "";
        //        admission.FatherName = model.FatherName ?? "";
        //        admission.FatherMobileNo = model.FatherMobileNo ?? "";
        //        admission.Gender = model.Gender ?? "";
        //        admission.EmailID = model.EmailID ?? "";
        //        admission.StudentMobileNo = model.StudentMobileNo ?? "";
        //        admission.TrainingBatch = model.TrainingBatch ?? "";
        //        admission.Semester = model.Semester ?? "";
        //        admission.MotherMobileNo = model.MotherMobileNo ?? "";
        //        admission.StudentStatus = model.StudentStatus ?? "";

        //        // ======================= IMAGE SAVE =======================
        //        if (!string.IsNullOrEmpty(Request.Form["CapturedImage"]))
        //        {
        //            string base64Image = Request.Form["CapturedImage"];
        //            if (base64Image.Contains(","))
        //                base64Image = base64Image.Split(',')[1]; // Remove prefix

        //            byte[] imageBytes = Convert.FromBase64String(base64Image);

        //            string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
        //            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

        //            string uniqueFileName = $"ID_{model.IDNo}_{DateTime.Now:yyyyMMddHHmmss}.png";
        //            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

        //            await System.IO.File.WriteAllBytesAsync(filePath, imageBytes);

        //            // Save filename in Image column as byte[] (store filename bytes)
        //            admission.Image = System.Text.Encoding.UTF8.GetBytes(uniqueFileName);
        //        }

        //        await _context.SaveChangesAsync();

        //        // ======================= LEDGER SAVE =======================
        //        var installmentNames = Request.Form["InstallmentName"].ToList();
        //        var paidAmounts = Request.Form["PaidAmount"].ToList();
        //        var dueDates = Request.Form["DueNextDate"].ToList();

        //        decimal ledgerDebitAmount = 0;
        //        decimal.TryParse(Request.Form["txtDebit"], out ledgerDebitAmount);

        //        decimal totalInstallments = paidAmounts.Sum(x => decimal.TryParse(x, out var val) ? val : 0);
        //        if (totalInstallments != ledgerDebitAmount)
        //        {
        //            TempData["Error"] = "Debit amount does not equal total of all installment amounts!";
        //            return RedirectToAction("AdmissionForm");
        //        }

        //        // Remove old debit ledger rows
        //        var oldLedgers = _context.Ledger.Where(l => l.IDNo == model.IDNo && l.TransactionType == "Debit").ToList();
        //        if (oldLedgers.Any())
        //        {
        //            _context.Ledger.RemoveRange(oldLedgers);
        //            await _context.SaveChangesAsync();
        //        }

        //        long maxID = _context.Ledger.Select(x => (long?)x.TransactionID).Max() ?? 10000;
        //        for (int i = 0; i < installmentNames.Count; i++)
        //        {
        //            maxID++;
        //            var ledgerRow = new Ledger
        //            {
        //                CollegeName = model.CollegeName,
        //                DateEntry = DateTime.Now,
        //                IDNo = model.IDNo,
        //                StudentName = model.StudentName,
        //                FatherName = model.FatherName,
        //                Course = model.Course,
        //                Semester = model.TrainingBatch,
        //                Session = model.Session,
        //                TransactionID = maxID,
        //                TransactionType = "Debit",
        //                FeeCategory = "General",
        //                ReceiptType = "Single",
        //                Debit = string.IsNullOrEmpty(paidAmounts[i]) ? 0 : Convert.ToInt32(paidAmounts[i]),
        //                InstallmentName = installmentNames[i],
        //                NextDateInstallment = dueDates[i],
        //                LedgerName = "Fee",
        //                Particulars = "Training Fee"
        //            };
        //            _context.Ledger.Add(ledgerRow);
        //        }

        //        await _context.SaveChangesAsync();

        //        TempData["Message"] = isNew ? "Admission added successfully!" : "Admission updated successfully!";
        //        return RedirectToAction("AdmissionForm");
        //    }

        //    return View(model);
        //}








        public IActionResult AdmissionForm()
        {
            ViewBag.RecordFound = false;
            ViewBag.UserRole = HttpContext.Session.GetString("UserRole") ?? "";
            // Get distinct companies
            var companies = _context.MasterCoursesnew
                .Select(c => c.Companies)
                .Distinct()
                .Select(name => new SelectListItem
                {
                    Value = name,
                    Text = name
                })
                .ToList();
            // Get distinct courses
            var courses = _context.MasterCourses
                .Select(c => c.Course)
                .Distinct()
                .Select(course => new SelectListItem
                {
                    Value = course,
                    Text = course
                })
                .ToList();
            // Get distinct MasterSession
            var Session = _context.MasterSession
                .Select(c => c.Session)
                .Distinct()
                .Select(Session => new SelectListItem
                {
                    Value = Session,
                    Text = Session
                })
                .ToList();
            // Get distinct MasterStudentCourses
            var Qualification = _context.MasterStudentCourses
                .Select(c => c.Course)
                .Distinct()
                .Select(Qualification => new SelectListItem
                {
                    Value = Qualification,
                    Text = Qualification
                })
                .ToList();
            // Get distinct MasterTrainingBatch
            var Batch = _context.MasterTrainingBatch
                .Select(c => c.TrainingBatch)
                .Distinct()
                .Select(TrainingBatch => new SelectListItem
                {
                    Value = TrainingBatch,
                    Text = TrainingBatch
                })
                .ToList();

            // TrainingType
            var normalizedBatches = _context.Admissions
     .Where(x => !string.IsNullOrWhiteSpace(x.TrainingBatch) &&
                 x.TrainingBatch != "0" &&
                 x.TrainingBatch != "Select")
     .Select(x => x.TrainingBatch.ToLower().Contains("month") ?
         x.TrainingBatch.Substring(0, x.TrainingBatch.ToLower().IndexOf("month")) + "Months" :
         x.TrainingBatch)
     .Distinct()
     .OrderBy(x => x)
     .Select(x => new SelectListItem
     {
         Value = x,
         Text = x
     })
     .ToList();

            var installments = _context.MasterInstallment
    .Select(i => new SelectListItem
    {
        Value = i.InstallmentName,
        Text = i.InstallmentName
    })
    .ToList();

            ViewBag.Installments = installments;





            ViewBag.Companies = companies;
            ViewBag.Courses = courses;
            ViewBag.Session = Session;
            ViewBag.Qualification = Qualification;
            ViewBag.Batch = Batch;
       
            ViewBag.TrainingBatch = normalizedBatches;
           // ViewBag.Semester = Semester;
            return View(new Admission());
        }
     

        [HttpGet]
        public async Task<IActionResult> GenerateAdmissionId()
        {
            // Get max 5-digit IDNo from Admissions
            long maxId = await _context.Admissions
                .Where(a => a.IDNo < 100000)
                .MaxAsync(a => (long?)a.IDNo) ?? 0;

            long newId = maxId + 1;

            return Ok(newId);
        }



        //[HttpPost]
        //public IActionResult AdmissionForm(Admission model, string command)
        //{
        //    if (command == "Find")
        //    {
        //        var admission = _context.Admissions.FirstOrDefault(a => a.IDNo == model.IDNo);

        //        if (admission != null)
        //        {
        //            model.Session = admission.Session ?? DBNull.Value.ToString();
        //            model.CollegeName = admission.CollegeName ?? DBNull.Value.ToString();
        //            model.CorrespondanceAddress = admission.CorrespondanceAddress ?? DBNull.Value.ToString();
        //            model.Qualification = admission.Qualification ?? DBNull.Value.ToString();
        //            model.Course = admission.Course ?? DBNull.Value.ToString();
        //            model.GroupName = admission.GroupName ?? DBNull.Value.ToString();
        //            model.AdmissionDate = admission.AdmissionDate.HasValue ? admission.AdmissionDate.Value : (DateTime?)null;
        //            model.Batch = admission.Batch ?? DBNull.Value.ToString();
        //            model.StudentName = admission.StudentName ?? DBNull.Value.ToString();
        //            model.FatherName = admission.FatherName ?? DBNull.Value.ToString();
        //            model.FatherMobileNo = admission.FatherMobileNo ?? DBNull.Value.ToString();
        //            model.TrainingBatch = admission.TrainingBatch ?? DBNull.Value.ToString();
        //            model.Sex = admission.Sex ?? DBNull.Value.ToString();
        //            model.EmailID = admission.EmailID ?? DBNull.Value.ToString();
        //            model.StudentMobileNo = admission.StudentMobileNo ?? DBNull.Value.ToString();
        //            model.MotherMobileNo = admission.MotherMobileNo ?? DBNull.Value.ToString();
        //            model.StudentStatus = admission.StudentStatus ?? DBNull.Value.ToString();
        //            model.InstallmentName = admission.InstallmentName ?? DBNull.Value.ToString();
        //            //model.Image = admission.Image;
        //        }

        //        LoadDropdowns();  // Reload dropdowns
        //        return View(model);
        //    }

        //    if (command == "Save")
        //    {
        //        if (ModelState.IsValid)
        //        {
        //            var admission = _context.Admissions.FirstOrDefault(a => a.IDNo == model.IDNo);

        //            if (admission != null)
        //            {

        //                admission.Session = model.Session ?? DBNull.Value.ToString();

        //                admission.CollegeName = model.CollegeName ?? DBNull.Value.ToString();
        //                admission.CorrespondanceAddress = model.CorrespondanceAddress ?? DBNull.Value.ToString();
        //                admission.Qualification = model.Qualification ?? DBNull.Value.ToString();
        //                admission.Course = model.Course ?? DBNull.Value.ToString();
        //                admission.GroupName = model.GroupName ?? DBNull.Value.ToString();
        //                admission.AdmissionDate = model.AdmissionDate ?? (DateTime?)null;
        //                admission.InstallmentID = model.InstallmentID ?? 0;

        //                admission.InstallmentDate = model.InstallmentDate ?? (DateTime?)null;
        //                admission.InstallmentName = model.InstallmentName ?? DBNull.Value.ToString();
        //                admission.Batch = model.Batch ?? DBNull.Value.ToString();
        //                admission.StudentName = model.StudentName ?? DBNull.Value.ToString();
        //                admission.FatherName = model.FatherName ?? DBNull.Value.ToString();
        //                admission.FatherMobileNo = model.FatherMobileNo ?? DBNull.Value.ToString();
        //                admission.Sex = model.Sex ?? DBNull.Value.ToString();
        //                admission.EmailID = model.EmailID ?? DBNull.Value.ToString();
        //                admission.StudentMobileNo = model.StudentMobileNo ?? DBNull.Value.ToString();
        //                admission.TrainingBatch = model.TrainingBatch ?? DBNull.Value.ToString();
        //                admission.MotherMobileNo = model.MotherMobileNo ?? DBNull.Value.ToString();
        //                admission.StudentStatus = model.StudentStatus ?? DBNull.Value.ToString();

        //                if (Request.Form.ContainsKey("CapturedImage") && !string.IsNullOrEmpty(Request.Form["CapturedImage"]))
        //                {
        //                    string base64Image = Request.Form["CapturedImage"];
        //                    if (base64Image.Contains(","))
        //                        base64Image = base64Image.Split(',')[1]; // remove data:image/png;base64,

        //                    byte[] imageBytes = Convert.FromBase64String(base64Image);
        //                    admission.Image = imageBytes;
        //                }
        //                else if (model.ImageFile != null && model.ImageFile.Length > 0)
        //                {
        //                    using (var ms = new MemoryStream())
        //                    {
        //                        model.ImageFile.CopyTo(ms);
        //                        admission.Image = ms.ToArray();
        //                    }
        //                }

        //                _context.Entry(admission).State = EntityState.Modified;
        //            }
        //            else
        //            {
        //                admission = new Admission
        //                {
        //                    IDNo = model.IDNo,
        //                    Session = model.Session ?? DBNull.Value.ToString(),
        //                    CollegeName = model.CollegeName ?? DBNull.Value.ToString(),
        //                    CorrespondanceAddress = model.CorrespondanceAddress ?? DBNull.Value.ToString(),
        //                    Qualification = model.Qualification ?? DBNull.Value.ToString(),
        //                    Course = model.Course ?? DBNull.Value.ToString(),
        //                    GroupName = model.GroupName ?? DBNull.Value.ToString(),
        //                    AdmissionDate = model.AdmissionDate ?? (DateTime?)null,
        //                    Batch = model.Batch ?? DBNull.Value.ToString(),
        //                    StudentName = model.StudentName ?? DBNull.Value.ToString(),
        //                    FatherName = model.FatherName ?? DBNull.Value.ToString(),
        //                    FatherMobileNo = model.FatherMobileNo ?? DBNull.Value.ToString(),
        //                    Sex = model.Sex ?? DBNull.Value.ToString(),
        //                    EmailID = model.EmailID ?? DBNull.Value.ToString(),
        //                    StudentMobileNo = model.StudentMobileNo ?? DBNull.Value.ToString(),
        //                    TrainingBatch = model.TrainingBatch ?? DBNull.Value.ToString(),
        //                    MotherMobileNo = model.MotherMobileNo ?? DBNull.Value.ToString(),
        //                    StudentStatus = model.StudentStatus ?? DBNull.Value.ToString(),
        //          InstallmentDate = model.InstallmentDate ?? (DateTime?)null,
        //                    InstallmentName = model.InstallmentName ?? DBNull.Value.ToString()
        //                };

        //                if (Request.Form.ContainsKey("CapturedImage") && !string.IsNullOrEmpty(Request.Form["CapturedImage"]))
        //                {
        //                    string base64Image = Request.Form["CapturedImage"];
        //                    if (base64Image.Contains(","))
        //                        base64Image = base64Image.Split(',')[1]; // remove data:image/png;base64,

        //                    byte[] imageBytes = Convert.FromBase64String(base64Image);
        //                    admission.Image = imageBytes;
        //                }
        //                else if (model.ImageFile != null && model.ImageFile.Length > 0)
        //                {
        //                    using (var ms = new MemoryStream())
        //                    {
        //                        model.ImageFile.CopyTo(ms);
        //                        admission.Image = ms.ToArray();
        //                    }
        //                }


        //                _context.Admissions.Add(admission);
        //            }
        //            if (Request.Form.ContainsKey("txtDebit") && decimal.TryParse(Request.Form["txtDebit"], out decimal debitAmount))
        //            {
        //                // Get next 5-digit TransactionID
        //                long newTransactionId = (_context.Ledger
        //                                            .Where(x => x.TransactionID >= 10000 && x.TransactionID <= 99999)
        //                                            .Select(x => (long?)x.TransactionID)
        //                                            .Max() ?? 10000) + 1;

        //                Ledger ledger = new Ledger
        //                {
        //                    CollegeName = model.CollegeName,
        //                    InstallmentName = model.InstallmentName,
        //                    InstallmentDate = DateTime.Now,
        //                    DateEntry = DateTime.Now,
        //                    IDNo = model.IDNo,
        //                    StudentName = model.StudentName,
        //                    FatherName = model.FatherName,
        //                    Course = model.Course,
        //                    Semester = model.TrainingBatch,
        //                    Debit = (int?)debitAmount,
        //                    Sex = model.Sex,
        //                    LedgerName = "Fee",
        //                    FeeCategory = "General",
        //                    ReceiptType = "Single",
        //                    TransactionType = "Debit",
        //                    Session = model.Session,
        //                    TransactionID = newTransactionId, 
        //                    Particulars = "Training Fee"
        //                };

        //                _context.Ledger.Add(ledger);
        //            }


        //            _context.SaveChanges();
        //            return RedirectToAction("AdmissionForm");
        //        }

        //        LoadDropdowns();
        //        return View(model);
        //    }

        //    LoadDropdowns();
        //    return View(model);
        //}

   


        //[HttpPost]
        //public IActionResult AdmissionForm(Admission model, string command)
        //{
        //    if (command == "Find")
        //    {
        //        var admission = _context.Admissions.FirstOrDefault(a => a.IDNo == model.IDNo);

        //        if (admission != null)
        //        {
        //            model.Session = admission.Session ?? DBNull.Value.ToString();
        //            model.CollegeName = admission.CollegeName ?? DBNull.Value.ToString();
        //            model.CorrespondanceAddress = admission.CorrespondanceAddress ?? DBNull.Value.ToString();
        //            model.Qualification = admission.Qualification ?? DBNull.Value.ToString();
        //            model.Course = admission.Course ?? DBNull.Value.ToString();
        //            model.GroupName = admission.GroupName ?? DBNull.Value.ToString();
        //            model.AdmissionDate = admission.AdmissionDate.HasValue ? admission.AdmissionDate.Value : (DateTime?)null;
        //            model.Batch = admission.Batch ?? DBNull.Value.ToString();
        //            model.StudentName = admission.StudentName ?? DBNull.Value.ToString();
        //            model.FatherName = admission.FatherName ?? DBNull.Value.ToString();
        //            model.FatherMobileNo = admission.FatherMobileNo ?? DBNull.Value.ToString();
        //            model.TrainingBatch = admission.TrainingBatch ?? DBNull.Value.ToString();
        //            model.Sex = admission.Sex ?? DBNull.Value.ToString();
        //            model.EmailID = admission.EmailID ?? DBNull.Value.ToString();
        //            model.StudentMobileNo = admission.StudentMobileNo ?? DBNull.Value.ToString();
        //            model.MotherMobileNo = admission.MotherMobileNo ?? DBNull.Value.ToString();
        //            model.StudentStatus = admission.StudentStatus ?? DBNull.Value.ToString();
        //            model.InstallmentName = admission.InstallmentName ?? DBNull.Value.ToString();
        //            model.InstallmentDate = admission.InstallmentDate ?? (DateTime?)null;
        //            model.InstallmentID = admission.InstallmentID ?? 0;
        //            //model.Image = admission.Image;
        //        }

        //        LoadDropdowns();  // Reload dropdowns
        //        return View(model);
        //    }

        //    if (command == "Save")
        //    {
        //        if (ModelState.IsValid)
        //        {

        //            var admission = _context.Admissions.FirstOrDefault(a => a.IDNo == model.IDNo);

        //            if (admission != null)
        //            {
        //                admission.Session = model.Session ?? DBNull.Value.ToString();
        //                admission.CollegeName = model.CollegeName ?? DBNull.Value.ToString();
        //                admission.CorrespondanceAddress = model.CorrespondanceAddress ?? DBNull.Value.ToString();
        //                admission.Qualification = model.Qualification ?? DBNull.Value.ToString();
        //                admission.Course = model.Course ?? DBNull.Value.ToString();
        //                admission.GroupName = model.GroupName ?? DBNull.Value.ToString();
        //                admission.AdmissionDate = model.AdmissionDate ?? (DateTime?)null;
        //                admission.Batch = model.Batch ?? DBNull.Value.ToString();
        //                admission.StudentName = model.StudentName ?? DBNull.Value.ToString();
        //                admission.FatherName = model.FatherName ?? DBNull.Value.ToString();
        //                admission.FatherMobileNo = model.FatherMobileNo ?? DBNull.Value.ToString();
        //                admission.Sex = model.Sex ?? DBNull.Value.ToString();
        //                admission.EmailID = model.EmailID ?? DBNull.Value.ToString();
        //                admission.StudentMobileNo = model.StudentMobileNo ?? DBNull.Value.ToString();
        //                admission.TrainingBatch = model.TrainingBatch ?? DBNull.Value.ToString();
        //                admission.MotherMobileNo = model.MotherMobileNo ?? DBNull.Value.ToString();
        //                admission.StudentStatus = model.StudentStatus ?? DBNull.Value.ToString();
        //                admission.InstallmentID = model.InstallmentID ?? 0;
        //                admission.InstallmentDate = model.InstallmentDate ?? (DateTime?)null;
        //                admission.InstallmentName = model.InstallmentName ?? DBNull.Value.ToString();

        //                if (Request.Form.ContainsKey("CapturedImage") && !string.IsNullOrEmpty(Request.Form["CapturedImage"]))
        //                {
        //                    string base64Image = Request.Form["CapturedImage"];
        //                    if (base64Image.Contains(","))
        //                        base64Image = base64Image.Split(',')[1]; // remove data:image/png;base64,

        //                    byte[] imageBytes = Convert.FromBase64String(base64Image);
        //                    admission.Image = imageBytes;
        //                }
        //                else if (model.ImageFile != null && model.ImageFile.Length > 0)
        //                {
        //                    using (var ms = new MemoryStream())
        //                    {
        //                        model.ImageFile.CopyTo(ms);
        //                        admission.Image = ms.ToArray();
        //                    }
        //                }

        //                _context.Entry(admission).State = EntityState.Modified;
        //            }
        //            else
        //            {
        //                admission = new Admission
        //                {
        //                    IDNo = model.IDNo,
        //                    Session = model.Session ?? DBNull.Value.ToString(),
        //                    CollegeName = model.CollegeName ?? DBNull.Value.ToString(),
        //                    CorrespondanceAddress = model.CorrespondanceAddress ?? DBNull.Value.ToString(),
        //                    Qualification = model.Qualification ?? DBNull.Value.ToString(),
        //                    Course = model.Course ?? DBNull.Value.ToString(),
        //                    GroupName = model.GroupName ?? DBNull.Value.ToString(),
        //                    AdmissionDate = model.AdmissionDate ?? (DateTime?)null,
        //                    Batch = model.Batch ?? DBNull.Value.ToString(),
        //                    StudentName = model.StudentName ?? DBNull.Value.ToString(),
        //                    FatherName = model.FatherName ?? DBNull.Value.ToString(),
        //                    FatherMobileNo = model.FatherMobileNo ?? DBNull.Value.ToString(),
        //                    Sex = model.Sex ?? DBNull.Value.ToString(),
        //                    EmailID = model.EmailID ?? DBNull.Value.ToString(),
        //                    StudentMobileNo = model.StudentMobileNo ?? DBNull.Value.ToString(),
        //                    TrainingBatch = model.TrainingBatch ?? DBNull.Value.ToString(),
        //                    MotherMobileNo = model.MotherMobileNo ?? DBNull.Value.ToString(),
        //                    StudentStatus = model.StudentStatus ?? DBNull.Value.ToString(),
        //                    InstallmentDate = model.InstallmentDate ?? (DateTime?)null,
        //                    InstallmentName = model.InstallmentName ?? DBNull.Value.ToString()
        //                };

        //                if (Request.Form.ContainsKey("CapturedImage") && !string.IsNullOrEmpty(Request.Form["CapturedImage"]))
        //                {
        //                    string base64Image = Request.Form["CapturedImage"];
        //                    if (base64Image.Contains(","))
        //                        base64Image = base64Image.Split(',')[1]; // remove data:image/png;base64,

        //                    byte[] imageBytes = Convert.FromBase64String(base64Image);
        //                    admission.Image = imageBytes;
        //                }
        //                else if (model.ImageFile != null && model.ImageFile.Length > 0)
        //                {
        //                    using (var ms = new MemoryStream())
        //                    {
        //                        model.ImageFile.CopyTo(ms);
        //                        admission.Image = ms.ToArray();
        //                    }
        //                }

        //                _context.Admissions.Add(admission);
        //            }

        //            _context.SaveChanges();


        //            // 2. Ledger Insert/Update with pending Installment check
        //            if (Request.Form.ContainsKey("txtDebit") && decimal.TryParse(Request.Form["txtDebit"], out decimal ledgerDebitAmount))
        //            {
        //                // Check pending installments first
        //                var installments = _context.Installment
        //                    .Where(i => i.IDNo == model.IDNo.ToString())
        //                    .OrderBy(i => i.DueDate)
        //                    .ToList();

        //                foreach (var inst in installments)
        //                {
        //                    // Calculate total paid from ledger for this installment type
        //                    decimal totalPaid = _context.Ledger
        //                        .Where(l => l.IDNo == model.IDNo && l.InstallmentName == inst.InstallmentType)
        //                        .Sum(l => (decimal?)l.Debit) ?? 0;

        //                    if (totalPaid < inst.Amount)
        //                    {
        //                        if (inst.InstallmentType != model.InstallmentName)
        //                        {
        //                            ModelState.AddModelError("", $"BEFORE '{inst.InstallmentType}' PAY YOUR PENDING FEE: {inst.Amount - totalPaid}");
        //                            LoadDropdowns();
        //                            return View(model);
        //                        }
        //                        break;
        //                    }
        //                }

        //                long newTransactionId = (_context.Ledger
        //                                            .Where(x => x.TransactionID >= 10000 && x.TransactionID <= 99999)
        //                                            .Select(x => (long?)x.TransactionID)
        //                                            .Max() ?? 10000) + 1;

        //                Ledger ledger = new Ledger
        //                {
        //                    CollegeName = model.CollegeName,
        //                    InstallmentName = model.InstallmentName,
        //                    InstallmentDate = DateTime.Now,
        //                    DateEntry = DateTime.Now,
        //                    IDNo = model.IDNo,
        //                    StudentName = model.StudentName,
        //                    FatherName = model.FatherName,
        //                    Course = model.Course,
        //                    Semester = model.TrainingBatch,
        //                    Debit = (int)ledgerDebitAmount,
        //                    Sex = model.Sex,
        //                    LedgerName = "Fee",
        //                    FeeCategory = "General",
        //                    ReceiptType = "Single",
        //                    TransactionType = "Debit",
        //                    Session = model.Session,
        //                    TransactionID = newTransactionId,
        //                    Particulars = "Training Fee"
        //                };

        //                _context.Ledger.Add(ledger);

        //                // Installment Insert/Update भी यहाँ करें
        //                if (model.InstallmentID.HasValue && model.InstallmentID.Value > 0)
        //                {
        //                    var installment = _context.Installment.FirstOrDefault(i => i.ID == model.InstallmentID.Value);
        //                    if (installment != null)
        //                    {
        //                        installment.IDNo = model.IDNo.ToString();
        //                        installment.DueDate = model.InstallmentDate ?? DateTime.Now;
        //                        installment.InstallmentType = model.InstallmentName ?? "";
        //                        installment.Amount = ledgerDebitAmount;

        //                        _context.Entry(installment).State = EntityState.Modified;
        //                    }
        //                }
        //                else
        //                {
        //                    var newInstallment = new Installment
        //                    {
        //                        IDNo = model.IDNo.ToString(),
        //                        DueDate = model.InstallmentDate ?? DateTime.Now,
        //                        InstallmentType = model.InstallmentName ?? "",
        //                        Amount = ledgerDebitAmount
        //                    };
        //                    _context.Installment.Add(newInstallment);
        //                }

        //                _context.SaveChanges();

        //                return RedirectToAction("AdmissionForm");
        //            }

        //            return RedirectToAction("AdmissionForm");
        //        }

        //        LoadDropdowns();
        //        return View(model);
        //    }

        //    LoadDropdowns();
        //    return View(model);
        //}


        private void LoadDropdowns()
        {
            ViewBag.Companies = _context.MasterCoursesnew
                .Select(c => c.Companies)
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
   



        //public IActionResult InstallmentDetails(string idNo)
        //{
        //    if (string.IsNullOrEmpty(idNo) || !double.TryParse(idNo, out double idNoDouble))
        //    {
        //        ViewBag.StudentIDNo = "";
        //        return View(new List<InstallmentViewModel>());
        //    }

        //    ViewBag.StudentIDNo = idNo;

        //    var installments = _context.instalmentRecord
        //    .Where(i => i.IDNo == idNo)
        //    .OrderBy(i => i.DueDate)
        //    .ToList();
        //    // Ledger entries लाओ
        //    var ledgerEntries = _context.Ledger
        //        .Where(l => l.IDNo == idNoDouble)
        //        .ToList();

        //    // ViewModel बनाओ और RemainingAmount निकालो
        //    List<InstallmentViewModel> installmentVMs = new List<InstallmentViewModel>();

        //    foreach (var inst in installments)
        //    {
        //        decimal totalPaid = ledgerEntries
        //            .Where(l => l.InstallmentStatus == inst.InstallmentType)
        //            .Sum(l => (decimal?)l.Debit) ?? 0;

        //        decimal? amountNullable = inst.Amount;
        //        decimal amount = amountNullable ?? 0;

        //        installmentVMs.Add(new InstallmentViewModel
        //        {
        //            ID = inst.ID,
        //            IDNo = inst.IDNo?.ToString(),
        //            DueDate = inst.DueDate,
        //            Amount = amount,
        //            InstallmentType = inst.InstallmentType,
        //            AmountPaid = totalPaid,
        //            RemainingAmount = amount - totalPaid
        //        });
        //    }

        //    return View(installmentVMs);
        //}

    }
}
