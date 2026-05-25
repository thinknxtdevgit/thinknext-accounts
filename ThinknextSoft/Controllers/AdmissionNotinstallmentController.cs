using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ThinknextSoft.Dbcontext;
using ThinknextSoft.Models;
using ThinknextSoft.Services;

namespace ThinknextSoft.Controllers
{
    [DynamicAuthorize]
    public class AdmissionNotinstallmentController : Controller
    {
        private readonly AppDbcontext _context;

        public AdmissionNotinstallmentController(AppDbcontext context)
        {
            _context = context;
        }
        public IActionResult Index()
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

        [HttpGet]
        public async Task<IActionResult> AdmissionFormfirst(long idNo)
        {
            var admission = await _context.Admissions.FirstOrDefaultAsync(a => a.IDNo == idNo);
            if (admission == null) return RedirectToAction("AdmissionFormfirst", "AdmissionNotinstallment");

            var ledger = await _context.Ledger.FirstOrDefaultAsync(l => l.IDNo == idNo);

            ViewBag.DebitAmount = ledger?.Debit ?? 0;
            ViewBag.Installments = ledger?.InstallmentName?.Split(',').ToList() ?? new List<string>();
            ViewBag.PaidAmounts = ledger?.InstallmentPaid?.Split(',').ToList() ?? new List<string>();
            ViewBag.DueDates = ledger?.NextDateInstallment?.Split(',').ToList() ?? new List<string>();

            // Populate all dropdowns
            LoadDropdowns();

            return View(admission);
        }
        [HttpPost]
        public async Task<IActionResult> AdmissionFormfirst(Admission model, Ledger modelledger, string command)
        {
            // Load dropdown values
            LoadDropdowns();

            if (command == "Find")
            {
                var admission = _context.Admissions.FirstOrDefault(a => a.IDNo == model.IDNo);
                //var Ledgertable = _context.Ledger.FirstOrDefault(a => a.IDNo == modelledger.IDNo);
                if (admission != null)
                {
                    // Fill Admission fields
                    model.Session = admission.Session;
                    model.CollegeName = admission.CollegeName;
                    model.CorrespondanceAddress = admission.CorrespondanceAddress;
                    model.Qualification = admission.Qualification;
                    model.Course = admission.Course;
                    model.GroupName = admission.GroupName;
                    model.AdmissionDate = admission.AdmissionDate;
                    model.Batch = admission.Batch;
                    model.StudentName = admission.StudentName;
                    model.FatherName = admission.FatherName;
                    model.FatherMobileNo = admission.FatherMobileNo;
                    model.TrainingBatch = admission.TrainingBatch;
                    model.Gender = admission.Gender;
                    model.EmailID = admission.EmailID;
                    model.StudentMobileNo = admission.StudentMobileNo;
                    model.MotherMobileNo = admission.MotherMobileNo;
                    model.StudentStatus = admission.StudentStatus;
                    var ledger = _context.Ledger.FirstOrDefault(l => l.IDNo == model.IDNo);
                    if (ledger != null)
                    {
                        // ✅ Store Debit Amount in ViewBag
                        ViewBag.DebitAmount = ledger.Debit ?? 0;

                        // ✅ Installment-related info
                        ViewBag.Installments = ledger.InstallmentName?.Split(',').ToList() ?? new List<string>();
                        ViewBag.PaidAmounts = ledger.InstallmentPaid?.Split(',').ToList() ?? new List<string>();
                        ViewBag.DueDates = ledger.NextDateInstallment?.Split(',').ToList() ?? new List<string>();
                    }

                    else
                    {
                        // If no ledger found
                        ViewBag.DebitAmount = 0;
                        ViewBag.Installments = new List<string>();
                        ViewBag.PaidAmounts = new List<string>();
                        ViewBag.DueDates = new List<string>();
                    }

                    ViewBag.Message = "Student record found successfully.";
                }
                else
                {
                    ViewBag.Message = "No record found for this ID.";
                    ViewBag.DebitAmount = 0;
                    ViewBag.Installments = new List<string>();
                    ViewBag.PaidAmounts = new List<string>();
                    ViewBag.DueDates = new List<string>();
                }
                return View(model);
            }


            if (command == "Save")
            {
                if (ModelState.IsValid)
                {
                    var admission = _context.Admissions.FirstOrDefault(a => a.IDNo == model.IDNo);
                    bool ledgerSaved = false;

                    if (admission != null)
                    {
                        // Update existing admission
                        admission.Session = model.Session ?? DBNull.Value.ToString();
                        admission.CollegeName = model.CollegeName ?? DBNull.Value.ToString();
                        admission.CorrespondanceAddress = model.CorrespondanceAddress ?? DBNull.Value.ToString();
                        admission.Qualification = model.Qualification ?? DBNull.Value.ToString();
                        admission.Course = model.Course ?? DBNull.Value.ToString();
                        admission.GroupName = model.GroupName ?? DBNull.Value.ToString();
                        admission.AdmissionDate = model.AdmissionDate;
                        admission.Batch = model.Batch ?? DBNull.Value.ToString();
                        admission.StudentName = model.StudentName ?? DBNull.Value.ToString();
                        admission.FatherName = model.FatherName ?? DBNull.Value.ToString();
                        admission.FatherMobileNo = model.FatherMobileNo ?? DBNull.Value.ToString();
                        admission.Gender = model.Gender ?? DBNull.Value.ToString();
                        admission.EmailID = model.EmailID ?? DBNull.Value.ToString();
                        admission.StudentMobileNo = model.StudentMobileNo ?? DBNull.Value.ToString();
                        admission.TrainingBatch = model.TrainingBatch ?? DBNull.Value.ToString();
                        admission.Semester = model.Semester ?? DBNull.Value.ToString();
                        admission.MotherMobileNo = model.MotherMobileNo ?? DBNull.Value.ToString();
                        admission.StudentStatus = model.StudentStatus ?? DBNull.Value.ToString();

                        // Image Handling
                        if (Request.Form.ContainsKey("CapturedImage") && !string.IsNullOrEmpty(Request.Form["CapturedImage"]))
                        {
                            string base64Image = Request.Form["CapturedImage"];
                            if (base64Image.Contains(","))
                                base64Image = base64Image.Split(',')[1];
                            admission.Image = Convert.FromBase64String(base64Image);
                        }
                        else if (model.ImageFile != null && model.ImageFile.Length > 0)
                        {
                            using (var ms = new MemoryStream())
                            {
                                model.ImageFile.CopyTo(ms);
                                admission.Image = ms.ToArray();
                            }
                        }
                    }
                    else
                    {
                        // New Admission
                        admission = new Admission
                        {
                            IDNo = model.IDNo,
                            Session = model.Session ?? DBNull.Value.ToString(),
                            CollegeName = model.CollegeName ?? DBNull.Value.ToString(),
                            CorrespondanceAddress = model.CorrespondanceAddress ?? DBNull.Value.ToString(),
                            Qualification = model.Qualification ?? DBNull.Value.ToString(),
                            Course = model.Course ?? DBNull.Value.ToString(),
                            GroupName = model.GroupName ?? DBNull.Value.ToString(),
                            AdmissionDate = model.AdmissionDate,
                            Batch = model.Batch ?? DBNull.Value.ToString(),
                            StudentName = model.StudentName ?? DBNull.Value.ToString(),
                            FatherName = model.FatherName ?? DBNull.Value.ToString(),
                            FatherMobileNo = model.FatherMobileNo ?? DBNull.Value.ToString(),
                            Gender = model.Gender ?? DBNull.Value.ToString(),
                            EmailID = model.EmailID ?? DBNull.Value.ToString(),
                            StudentMobileNo = model.StudentMobileNo ?? DBNull.Value.ToString(),
                            TrainingBatch = model.TrainingBatch ?? DBNull.Value.ToString(),
                            Semester = model.Semester ?? DBNull.Value.ToString(),
                            MotherMobileNo = model.MotherMobileNo ?? DBNull.Value.ToString(),
                            StudentStatus = model.StudentStatus ?? DBNull.Value.ToString()
                        };

                        // Image Handling
                        if (Request.Form.ContainsKey("CapturedImage") && !string.IsNullOrEmpty(Request.Form["CapturedImage"]))
                        {
                            string base64Image = Request.Form["CapturedImage"];
                            if (base64Image.Contains(","))
                                base64Image = base64Image.Split(',')[1];
                            admission.Image = Convert.FromBase64String(base64Image);
                        }
                        else if (model.ImageFile != null && model.ImageFile.Length > 0)
                        {
                            using (var ms = new MemoryStream())
                            {
                                model.ImageFile.CopyTo(ms);
                                admission.Image = ms.ToArray();
                            }
                        }

                        _context.Admissions.Add(admission);
                    }


                    var installmentNames = Request.Form["InstallmentName"].ToList();
                    var paidAmounts = Request.Form["PaidAmount"].ToList();
                    var dueDates = Request.Form["DueNextDate"].ToList();

                    string allInstallments = string.Join(",", installmentNames);
                    string allPaidAmounts = string.Join(",", paidAmounts);
                    string allDueDates = string.Join(",", dueDates);

                    decimal ledgerDebitAmount = 0;
                    if (Request.Form.ContainsKey("txtDebit"))
                    {
                        decimal.TryParse(Request.Form["txtDebit"], out ledgerDebitAmount);
                    }

                    // Check if ledger already exists for this student
                    var ledger = _context.Ledger.FirstOrDefault(l => l.IDNo == model.IDNo && l.TransactionType == "Debit");

                    if (ledger != null)
                    {
                        // Update existing ledger
                        ledger.CollegeName = model.CollegeName;
                        ledger.DateEntry = DateTime.Now;
                        ledger.StudentName = model.StudentName;
                        ledger.FatherName = model.FatherName;
                        ledger.Course = model.Course;
                        ledger.Semester = model.TrainingBatch;
                        ledger.Session = model.Session;
                        ledger.Debit = (int)ledgerDebitAmount;
                        ledger.InstallmentName = allInstallments;
                        ledger.InstallmentPaid = allPaidAmounts;
                        ledger.NextDateInstallment = allDueDates;
                        ledger.LedgerName = "Fee";
                        ledger.Particulars = "Training Fee";
                    }
                    else
                    {
                        // New Ledger
                        long lastTransactionId = (_context.Ledger
                            .Where(x => x.TransactionID >= 10000 && x.TransactionID <= 99999)
                            .Select(x => (long?)x.TransactionID)
                            .Max() ?? 10000) + 1;

                        ledger = new Ledger
                        {
                            CollegeName = model.CollegeName,
                            DateEntry = DateTime.Now,
                            IDNo = model.IDNo,
                            StudentName = model.StudentName,
                            FatherName = model.FatherName,
                            Course = model.Course,
                            Semester = model.TrainingBatch,
                            Session = model.Session,
                            TransactionID = lastTransactionId,
                            TransactionType = "Debit",
                            FeeCategory = "General",
                            ReceiptType = "Single",
                            Debit = (int)ledgerDebitAmount,
                            InstallmentName = allInstallments,
                            InstallmentPaid = allPaidAmounts,
                            NextDateInstallment = allDueDates,
                            LedgerName = "Fee",
                            Particulars = "Training Fee"
                        };

                        _context.Ledger.Add(ledger);
                    }

                    _context.SaveChanges();
                    string smsMessage = $"Dear {model.StudentName},\n" +
                                 $"Your fee of Rs.{ledgerDebitAmount} has been debited.\n" +
                                 $"Installments: {allInstallments}.\n" +
                                 $"Thank you.";

                    //  Send SMS
                    var smsService = HttpContext.RequestServices.GetRequiredService<SmsService>();
                    await smsService.SendSmsAsync(model.StudentMobileNo, smsMessage);
                    return RedirectToAction("AdmissionForm");
                }

                return View(model);
            }
            else if (command == "Update")
            {
                if (ModelState.IsValid)
                {
                    var admission = _context.Admissions.FirstOrDefault(a => a.IDNo == model.IDNo);
                    if (admission != null)
                    {
                        // Update existing admission record
                        admission.Session = model.Session ?? DBNull.Value.ToString();
                        admission.CollegeName = model.CollegeName ?? DBNull.Value.ToString();
                        admission.CorrespondanceAddress = model.CorrespondanceAddress ?? DBNull.Value.ToString();
                        admission.Qualification = model.Qualification ?? DBNull.Value.ToString();
                        admission.Course = model.Course ?? DBNull.Value.ToString();
                        admission.GroupName = model.GroupName ?? DBNull.Value.ToString();
                        admission.AdmissionDate = model.AdmissionDate;
                        admission.Batch = model.Batch ?? DBNull.Value.ToString();
                        admission.StudentName = model.StudentName ?? DBNull.Value.ToString();
                        admission.FatherName = model.FatherName ?? DBNull.Value.ToString();
                        admission.FatherMobileNo = model.FatherMobileNo ?? DBNull.Value.ToString();
                        admission.Gender = model.Gender ?? DBNull.Value.ToString();
                        admission.EmailID = model.EmailID ?? DBNull.Value.ToString();
                        admission.StudentMobileNo = model.StudentMobileNo ?? DBNull.Value.ToString();
                        admission.TrainingBatch = model.TrainingBatch ?? DBNull.Value.ToString();
                        admission.Semester = model.Semester ?? DBNull.Value.ToString();
                        admission.MotherMobileNo = model.MotherMobileNo ?? DBNull.Value.ToString();
                        admission.StudentStatus = model.StudentStatus ?? DBNull.Value.ToString();

                        // Image update (if new captured or uploaded)
                        if (Request.Form.ContainsKey("CapturedImage") && !string.IsNullOrEmpty(Request.Form["CapturedImage"]))
                        {
                            string base64Image = Request.Form["CapturedImage"];
                            if (base64Image.Contains(",")) base64Image = base64Image.Split(',')[1];
                            admission.Image = Convert.FromBase64String(base64Image);
                        }
                        else if (model.ImageFile != null && model.ImageFile.Length > 0)
                        {
                            using (var ms = new MemoryStream())
                            {
                                model.ImageFile.CopyTo(ms);
                                admission.Image = ms.ToArray();
                            }
                        }

                        // ---- Update Ledger ----
                        var ledger = _context.Ledger.FirstOrDefault(l => l.IDNo == model.IDNo && l.TransactionType == "Debit");
                        var installmentNames = Request.Form["InstallmentName"].ToList();
                        var paidAmounts = Request.Form["PaidAmount"].ToList();
                        var dueDates = Request.Form["DueNextDate"].ToList();

                        string allInstallments = string.Join(",", installmentNames);
                        string allPaidAmounts = string.Join(",", paidAmounts);
                        string allDueDates = string.Join(",", dueDates);

                        decimal.TryParse(Request.Form["txtDebit"], out decimal ledgerDebitAmount);

                        if (ledger != null)
                        {
                            ledger.CollegeName = model.CollegeName;
                            ledger.DateEntry = DateTime.Now;
                            ledger.StudentName = model.StudentName;
                            ledger.FatherName = model.FatherName;
                            ledger.Course = model.Course;
                            ledger.Semester = model.TrainingBatch;
                            ledger.Session = model.Session;
                            ledger.Debit = (int)ledgerDebitAmount;
                            ledger.InstallmentName = allInstallments;
                            ledger.InstallmentPaid = allPaidAmounts;
                            ledger.NextDateInstallment = allDueDates;
                            ledger.LedgerName = "Fee";
                            ledger.Particulars = "Training Fee";
                        }

                        await _context.SaveChangesAsync();

                        TempData["Message"] = "Record updated successfully!";
                        return RedirectToAction("AdmissionFormfirst");
                    }

                    TempData["Error"] = "Record not found for update!";
                }

                return View(model);
            }

            return View(model);
        }


        public IActionResult AdmissionFormfirst()
        {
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












    }
}
