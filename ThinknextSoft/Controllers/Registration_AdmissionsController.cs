using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Asn1.IsisMtt.X509;
using ThinknextSoft.Dbcontext;
using ThinknextSoft.Models;

namespace ThinknextSoft.Controllers
{
    public class Registration_AdmissionsController : Controller
    {
        private readonly AppDbcontext _context;
        private readonly IWebHostEnvironment _env;

        public Registration_AdmissionsController(AppDbcontext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
   
        public IActionResult Registration_Admissions()
        {
            ViewBag.StudentCollege = _context.MasterStudentCollege
           .Select(c => new SelectListItem { Value = c.StudentCollege, Text = c.StudentCollege })
           .Distinct().ToList();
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
        [HttpPost]
        public IActionResult AddStudentCollege([FromBody] MasterStudentCollege model)
        {

            if (string.IsNullOrWhiteSpace(model.StudentCollege))
                return Json(new { success = false, message = "Batch Codes name required." });

            try
            {
                //  Duplicate check (case-insensitive)
                bool exists = _context.MasterStudentCollege
                    .Any(x => x.StudentCollege.ToLower() == model.StudentCollege.ToLower());

                if (exists)
                {
                    return Json(new { success = false, message = "This Student College name already exists." });
                }

                //  Add new record
                _context.MasterStudentCollege.Add(model);
                _context.SaveChanges();

                return Json(new { success = true, message = "Student College added successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Registration_Admissions(Admission model, Ledger modelledger, string command)
        {
            LoadDropdowns();

            string userRole = HttpContext.Session.GetString("UserRole") ?? "";
            var userId = HttpContext.Session.GetInt32("UserId");

            // ================= FIND =================
            if (command == "Find")
            {
                var admission = await _context.Admissions.FirstOrDefaultAsync(a => a.IDNo == model.IDNo);
                var enquiry = await _context.Enquiries
       .FirstOrDefaultAsync(x => x.IDNo == model.IDNo.ToString());
                if (admission != null)
                {
                    model = admission;
                    ViewBag.Message = "Record found";
                }
                else
                {
                    ViewBag.Message = "No record found";
                }
                  if (admission != null)
                {
                    model = admission;

                    // Get all debit ledger rows
                    var ledgerRows = await _context.Ledger
                        .Where(l => l.IDNo == model.IDNo && l.TransactionType == "Debit")
                        .ToListAsync();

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
                }
                else
                {
                    ViewBag.Message = "No record found for this ID.";
                    ViewBag.DebitAmount = 0;
                    ViewBag.InstallmentsList = new List<InstallmentViewModel>();
                }

                return View(model);
            }

            // ================= SAVE / UPDATE =================
            if (command == "Save" || command == "Update")
            {
                if (!ModelState.IsValid)
                    return View(model);

                // ---------------- FIND EXISTING ----------------
                var admission = await _context.Admissions.FirstOrDefaultAsync(a => a.IDNo == model.IDNo);
                var ledgerExists = await _context.Ledger.AnyAsync(l => l.IDNo == model.IDNo && l.TransactionType == "Debit");
                var enquiry = await _context.Enquiries
    .FirstOrDefaultAsync(x => x.IDNo == model.IDNo.ToString());
                bool isNew = admission == null;

                if (isNew)
                {
                    admission = new Admission { IDNo = model.IDNo };
                    _context.Admissions.Add(admission);
                }

                // ================= ROLE CHECK =================

                if (command == "Update")
                {
                    if (ledgerExists && userRole != "Admin")
                    {
                        TempData["Error"] = "Only Admin can update records when ledger exists.";
                        return RedirectToAction("Registration_Admissions");
                    }

                    if (userRole == "Supervisor" && ledgerExists)
                    {
                        TempData["Error"] = "Supervisor cannot update existing ledger records.";
                        return RedirectToAction("Registration_Admissions");
                    }
                }

                // ================= UPDATE ADMISSION FIELDS =================
                if (model.TrainingMode == "NA")
                {
                    model.Status = "NA";
                    admission.TrainingMode = null;
                }
                else
                {
                    admission.TrainingMode = model.TrainingMode ?? "";
                }
                admission.Session = model.Session ?? "";
                admission.CollegeName = model.CollegeName ?? "";
                admission.Course = model.Course ?? "";
                admission.StudentName = model.StudentName ?? "";
                admission.FatherName = model.FatherName ?? "";
                admission.StudentMobileNo = model.StudentMobileNo ?? "";
                admission.EmailID = model.EmailID ?? "";
                admission.Gender = model.Gender ?? "";
                admission.CorrespondanceAddress = model.CorrespondanceAddress ?? "";
                admission.TrainingBatch = model.TrainingBatch ?? "";
                admission.StudentStatus = model.StudentStatus ?? "";
                admission.Status = model.Status;
                admission.AdmissionDate = model.AdmissionDate;

                admission.UserID = userId?.ToString() ?? "";

                // ================= SAVE IMAGE =================
                if (!string.IsNullOrEmpty(Request.Form["CapturedImage"]))
                {
                    string base64 = Request.Form["CapturedImage"];
                    if (base64.Contains(",")) base64 = base64.Split(',')[1];

                    byte[] img = Convert.FromBase64String(base64);

                    string folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
                    if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

                    string fileName = $"ID_{model.IDNo}_{DateTime.Now:yyyyMMddHHmmss}.png";
                    string path = Path.Combine(folder, fileName);

                    await System.IO.File.WriteAllBytesAsync(path, img);

                    admission.Image = System.Text.Encoding.UTF8.GetBytes(fileName);
                }

                await _context.SaveChangesAsync();

                // ================= LEDGER LOGIC =================
                var installmentNames = Request.Form["InstallmentName"].ToList();
                var paidAmounts = Request.Form["PaidAmount"].ToList();
                var dueDates = Request.Form["DueNextDate"].ToList();

                decimal totalInstallment = paidAmounts.Sum(x => decimal.TryParse(x, out var v) ? v : 0);
                decimal debit = 0;
                decimal.TryParse(Request.Form["txtDebit"], out debit);

                if (installmentNames.Count > 0 && totalInstallment != debit)
                {
                    TempData["Error"] = "Installment mismatch!";
                    return RedirectToAction("Registration_Admissions");
                }

                // ================= INSERT / UPDATE LEDGER =================
                if (!ledgerExists)
                {
                    if (userRole == "Admin" || userRole == "Supervisor")
                    {
                        long maxId = _context.Ledger.Select(x => (long?)x.TransactionID).Max() ?? 10000;

                        for (int i = 0; i < installmentNames.Count; i++)
                        {
                            _context.Ledger.Add(new Ledger
                            {
                                TransactionID = ++maxId,
                                IDNo = model.IDNo,

                                // 🔥 SAFE FIX (IMPORTANT)
                                CollegeName = model.CollegeName ?? "",
                                Session = model.Session ?? "",
                                Course = model.Course ?? "",
                                StudentName = model.StudentName ?? "",
                                FatherName = model.FatherName ?? "",
                                Semester = model.TrainingBatch,
                                UserID = userId?.ToString() ?? "",
                                TransactionType = "Debit",
                                InstallmentName = installmentNames[i],
                                Debit = string.IsNullOrEmpty(paidAmounts[i]) ? 0 : Convert.ToInt32(paidAmounts[i]),
                             
                                NextDateInstallment = dueDates[i],
                                DateEntry = DateTime.Now,
                                LedgerName = "Fee",
                                Particulars = "Training Fee"
                            });
                        }

                        await _context.SaveChangesAsync();
                        Console.WriteLine("Before Webhook");
                        await SendToPabbly(admission, enquiry);
                        Console.WriteLine("After Webhook");
                    }
                }
                else
                {
                    // UPDATE ONLY ADMIN
                    if (userRole != "Admin")
                    {
                        TempData["Error"] = "Only Admin can update existing ledger.";
                        return RedirectToAction("Registration_Admissions");
                    }

                    var old = _context.Ledger
                        .Where(l => l.IDNo == model.IDNo && l.TransactionType == "Debit")
                        .ToList();

                    _context.Ledger.RemoveRange(old);
                    await _context.SaveChangesAsync();

                    long maxId = _context.Ledger.Select(x => (long?)x.TransactionID).Max() ?? 10000;

                    for (int i = 0; i < installmentNames.Count; i++)
                    {
                        _context.Ledger.Add(new Ledger
                        {
                            TransactionID = ++maxId,
                            IDNo = model.IDNo,
                            UserID = userId?.ToString() ?? "",
                            TransactionType = "Debit",
                            InstallmentName = installmentNames[i],
                            Debit = string.IsNullOrEmpty(paidAmounts[i]) ? 0 : Convert.ToInt32(paidAmounts[i]),
                            NextDateInstallment = dueDates[i],
                            DateEntry = DateTime.Now,
                            LedgerName = "Fee",
                            ReceiptType = "Single",
                            Particulars = "Training Fee"
                        });
                    }
                
                    await _context.SaveChangesAsync();
                   
                }

                TempData["Message"] = isNew ? "Saved successfully" : "Updated successfully";
                return RedirectToAction("Registration_Admissions");
            }

            return View(model);
        }


        private async Task SendToPabbly(Admission admission, Enquiry enquiry)
        {
            Console.WriteLine("========== Pabbly Webhook ==========");

            Console.WriteLine($"IDNo : {admission.IDNo}");
            Console.WriteLine($"StudentName : {admission.StudentName}");
            Console.WriteLine($"Email : {admission.EmailID}");
            Console.WriteLine($"Mobile : {admission.StudentMobileNo}");
            Console.WriteLine($"StudentPhotoPath : {enquiry.StudentPhotoPath}");

            string imageName = admission.Image != null
                ? System.Text.Encoding.UTF8.GetString(admission.Image)
                : "";

            Console.WriteLine($"Image : {imageName}");

            using (HttpClient client = new HttpClient())
            {
                string url =
                    "https://connect.pabbly.com/workflow/sendwebhookdata/IjU3NjcwNTY5MDYzNTA0MzA1MjY4NTUzMjUxMzYi_pc"
                    + "?IDNo=" + Uri.EscapeDataString(admission.IDNo.ToString())
                    + "&StudentName=" + Uri.EscapeDataString(admission.StudentName ?? "")
                    + "&Email=" + Uri.EscapeDataString(admission.EmailID ?? "")
                    + "&MobileNumber=" + Uri.EscapeDataString(admission.StudentMobileNo ?? "")
                        + "&StudentPhoto=" + (enquiry.StudentPhotoPath ?? "");
                Console.WriteLine("Webhook URL:");
                Console.WriteLine(url);

                HttpResponseMessage response = await client.GetAsync(url);

                Console.WriteLine($"Status Code : {response.StatusCode}");

                string result = await response.Content.ReadAsStringAsync();

                Console.WriteLine("Response:");
                Console.WriteLine(result);

                Console.WriteLine("====================================");
            }
        }

        public async Task<IActionResult> PrintAdmission(int id)
        {
            var admission = await _context.Admissions
                .FirstOrDefaultAsync(x => x.IDNo == id);

            if (admission == null)
            {
                return NotFound();
            }

            var ledger = await _context.Ledger
                .Where(x => x.IDNo == id)
                .OrderBy(x => x.DateEntry)
                .ToListAsync();

            ViewBag.Ledger = ledger;

            return View(admission);
        }










        private void LoadDropdowns()
        {
            ViewBag.BatchCode = _context.MasterBatchCodes
                .Select(c => c.BatchCode)
                .Distinct()
                .Select(codes => new SelectListItem { Value = codes, Text = codes })
                .ToList();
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

     

    }
}
