using Microsoft.AspNetCore.Mvc;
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
using System.Text;
using ClosedXML.Excel;
using System.Linq;
namespace ThinknextSoft.Controllers
{
   // [DynamicAuthorize]
    public class EnquirytoAdmissionController : Controller
    {


    private readonly AppDbcontext _context;
        private readonly IWebHostEnvironment _env;

        public EnquirytoAdmissionController(AppDbcontext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }



        

        [HttpGet]
        public IActionResult Registration_Joining_Details(DateTime? startDate, DateTime? endDate)
        {
            var role = HttpContext.Session.GetString("UserRole");
            var userId = HttpContext.Session.GetInt32("UserId");
            //  Editor ke liye date compulsory
            if (role == "Editor" && !startDate.HasValue && !endDate.HasValue)
            {
                return View(new List<Admission>());
            }

            var query = _context.Admissions.AsQueryable();

            //  ROLE BASED FILTER
            if (role == "Editor")
            {
                // Editor ko Join wala data nahi dikhega
                query = query.Where(x => x.Joinstatus != "Join" || x.Joinstatus == null);
            }
            else if (role == "Supervisor")
            {
                // Supervisor ko sirf Requested
                query = query.Where(x => x.Joinstatus == "Requested");
            }

            //  DATE FILTER (optional for Supervisor)
            if (startDate.HasValue)
            {
                query = query.Where(x => x.AdmissionDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                DateTime end = endDate.Value.Date.AddDays(1).AddSeconds(-1);
                query = query.Where(x => x.AdmissionDate <= end);
            }

            var data = query
                .OrderByDescending(x => x.AdmissionDate)
                .ToList();

            return View(data);
        }



        public IActionResult UpdateStatus(int id, string Joinstatus)
        {
            var role = HttpContext.Session.GetString("UserRole");
            var userId = HttpContext.Session.GetInt32("UserID");
            // Editor restriction
            if (role == "Editor" && (Joinstatus == "Join" || Joinstatus == "Not Approved"))
            {
                return Unauthorized();
            }

            // Admin restriction (optional)
            if (role == "Supervisor" && (Joinstatus == "Requested" || Joinstatus == "Not Joined"))
            {
                return Unauthorized();
            }

            var record = _context.Admissions.FirstOrDefault(x => x.IDNo == id);
            if (record != null)
            {
                record.Joinstatus = Joinstatus;

                record.UserID = role;
                
                _context.SaveChanges();
            }

            TempData["SuccessMessage"] = "Status updated successfully";
            return RedirectToAction("Registration_Joining_Details");
        }













        [HttpPost]
        public async Task<IActionResult> Find(Ledger ledger)
        {
            LoadDropdowns();
            double id = ledger.IDNo ?? 0;

            if (ledger.IDNo == null || ledger.IDNo == 0)
            {
                ViewBag.Message = " ID No!";
             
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

            if (admission == null)
            {
                ViewBag.Message = "No record found for this ID.";
            }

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

         
            return View("AssignBatchCode", model);
        }

        [HttpGet]
        public async Task<IActionResult> AssignBatchCode(double? idNo)
        {
            LoadDropdowns();
            if (idNo.HasValue && idNo > 0)
            {
                var ledger = new Ledger { IDNo = idNo.Value };
                var admission = await _context.Admissions
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.IDNo == idNo.Value);
                if (admission != null)
                {
                    return await Find(ledger);
                }
                else
                {
                    ViewBag.Message = "No record found for this ID.";
                    var model = new LedgerAdmissionViewModel
                    {
                        Ledger = new Ledger { IDNo = idNo },
                        Admission = new Admission(),
                        Installments = new List<InstallmentViewModel>(),
                        FeeHistory = new List<Ledger>()
                    };
                    return View(model);
                }
            }
            else
            {
                var model = new LedgerAdmissionViewModel
                {
                    Ledger = new Ledger(),
                    Admission = new Admission(),
                    Installments = new List<InstallmentViewModel>(),
                    FeeHistory = new List<Ledger>()
                };
                return View(model);
            }
        }
        [HttpPost]
        public async Task<IActionResult> AssignBatchCodes(LedgerAdmissionViewModel model)
        {
            if (model?.Admission == null || model.Ledger == null)
            {
                return BadRequest();
            }

            var admission = await _context.Admissions
                .FirstOrDefaultAsync(x => x.IDNo == model.Ledger.IDNo);

            if (admission == null)
            {
                return NotFound();
            }

            //  ONLY BatchCode update
            admission.BatchCode = model.Admission.BatchCode; admission.BatchTiming = model.Admission.BatchTiming;

            _context.Admissions.Update(admission);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Batch Code Save Successfully";

            return RedirectToAction("AssignBatchCode");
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
        public IActionResult AddBatchCodes([FromBody] MasterBatchCodes model)
        {
            
                if (string.IsNullOrWhiteSpace(model.BatchCode))
                    return Json(new { success = false, message = "Batch Codes name required." });

                try
                {
                    //  Duplicate check (case-insensitive)
                    bool exists = _context.MasterBatchCodes
                        .Any(x => x.BatchCode.ToLower() == model.BatchCode.ToLower());

                    if (exists)
                    {
                        return Json(new { success = false, message = "This Batch Codes name already exists." });
                    }

                    //  Add new record
                    _context.MasterBatchCodes.Add(model);
                    _context.SaveChanges();

                    return Json(new { success = true, message = "Batch Codes added successfully." });
                }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.InnerException?.Message ?? ex.Message
                });
            }
        }


        [HttpGet]
        public IActionResult GetBatchCodes()
        {
            var batchCodes = _context.MasterBatchCodes
                .OrderBy(x => x.BatchCode)
                .Select(x => x.BatchCode)
                .ToList();

            return Json(batchCodes);
        }

        [HttpGet]
        public IActionResult GetStudentsByBatchCode(string batchCode)
        {
            if (string.IsNullOrEmpty(batchCode))
                return Json(new List<object>());

            var students = _context.Admissions
                .AsNoTracking()
                .Where(x =>
                    x.BatchCode != null &&
                    (
                        x.BatchCode == batchCode ||
                        x.BatchCode.StartsWith(batchCode + ",") ||
                        x.BatchCode.EndsWith(", " + batchCode) ||
                        x.BatchCode.Contains(", " + batchCode + ",")
                    )
                )
                .Select(x => new
                {
                    x.IDNo,
                    x.StudentName,
                    x.StudentMobileNo,
                    x.Course,
                    x.BatchCode
                })
                .ToList();

            return Json(students);
        }




        public IActionResult ExportAllEnquiries()
        {
            // Fetch all enquiries from database
            var enquiries = _context.Enquiries.OrderByDescending(e => e.EnquiryNo)
                .Select(e => new
                {
                    e.EnquiryNo,
                    e.StudentName,
                    e.FatherName,
                    e.MobileNumber,
                    e.WhatsAppNumber,
                    e.Email,
                    e.PursingStatus,
                    e.CollegeName,
                    e.Course,
                    e.Batch,
                    e.TrainingDuration,
                    e.TrainingType,
                    e.CoursesInterestedIn,
                    e.Address,
                    e.Category,
                    e.EduBackground,
                    e.StudentPhotoPath,
                    e.CoursesOpted,
                    e.Amount_To_Pay,
                    e.Feedback,
                    e.Counselor,
                    e.EnquiryHandledBy,
                    e.DateOfAdmission,
                    e.Registration,
                    e.Gender
                }).Take(1500)
                .ToList();

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Enquiries");

                // Add header row
                var properties = enquiries.FirstOrDefault()?.GetType().GetProperties();
                if (properties != null)
                {
                    for (int col = 0; col < properties.Length; col++)
                    {
                        worksheet.Cell(1, col + 1).Value = properties[col].Name;
                        worksheet.Cell(1, col + 1).Style.Font.Bold = true;
                    }

                    // Add data rows
                    for (int row = 0; row < enquiries.Count; row++)
                    {
                        for (int col = 0; col < properties.Length; col++)
                        {
                            var value = properties[col].GetValue(enquiries[row]);
                            worksheet.Cell(row + 2, col + 1).Value = value;
                        }
                    }

                    worksheet.Columns().AdjustToContents(); // Auto-fit columns
                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    stream.Position = 0;
                    return File(
                        stream.ToArray(),
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "AllEnquiries.xlsx"
                    );
                }
            }
        }

        //[HttpGet]
        //public IActionResult List()
        //{
        //    var data = _context.Enquiries
        //.OrderByDescending(e => e.EnquiryNo)
        //.Take(600) // 
        //.ToList();
        //    //var data = _context.Enquiries
        //    //    .OrderByDescending(e => e.EnquiryNo)
        //    //    .ToList();

        //    return View(data);
        //}





        [HttpGet]
        public IActionResult List(DateTime? fromDate, DateTime? toDate, string dateFilter = "BetweenDate")
        {
            // Default current date
            if (!fromDate.HasValue)
                fromDate = DateTime.Today;

            if (!toDate.HasValue)
                toDate = DateTime.Today;

            ViewBag.FromDate = fromDate.Value.ToString("yyyy-MM-dd");
            ViewBag.ToDate = toDate.Value.ToString("yyyy-MM-dd");
            ViewBag.DateFilter = dateFilter;

            var query = _context.Enquiries.AsQueryable();

            if (dateFilter == "BetweenDate")
            {
                query = query.Where(x => x.CurrentDate.HasValue &&
                                         x.CurrentDate.Value.Date >= fromDate.Value.Date &&
                                         x.CurrentDate.Value.Date <= toDate.Value.Date);
            }

            var data = query
                .OrderByDescending(x => x.EnquiryNo)
                .ToList();

            return View(data);
        }




        [HttpGet]
        public IActionResult ListAdmission(DateTime? fromDate, DateTime? toDate, string? trainingStatus)
        {
            // Initial load behavior: default to today when no filters at all are selected
            if (!fromDate.HasValue && !toDate.HasValue && string.IsNullOrEmpty(trainingStatus))
            {
                fromDate = DateTime.Today;
                toDate = DateTime.Today;
            }

            ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd") ?? "";
            ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd") ?? "";
            ViewBag.SelectedTrainingStatus = trainingStatus ?? "All";

            var admissionsQuery = _context.Admissions.AsQueryable();

            if (fromDate.HasValue)
            {
                var from = fromDate.Value.Date;
                admissionsQuery = admissionsQuery.Where(a => a.RigistationDate.HasValue && a.RigistationDate.Value.Date >= from);
            }

            if (toDate.HasValue)
            {
                var to = toDate.Value.Date;
                admissionsQuery = admissionsQuery.Where(a => a.RigistationDate.HasValue && a.RigistationDate.Value.Date <= to);
            }

            if (!string.IsNullOrEmpty(trainingStatus) && trainingStatus != "All")
            {
                if (trainingStatus == "Online")
                {
                    admissionsQuery = admissionsQuery.Where(a => a.TrainingMode == "Online");
                }
                else if (trainingStatus == "Offline")
                {
                    admissionsQuery = admissionsQuery.Where(a => a.TrainingMode == "Offline");
                }
                else if (trainingStatus == "NA")
                {
                    admissionsQuery = admissionsQuery.Where(a => a.TrainingMode == "NA" || a.Status == "NA");
                }
            }

            // STEP 1: Get Admission IDs
            var admissionIds = admissionsQuery
                .Select(a => a.IDNo)
                .Distinct()
                .ToList();

            // STEP 2: Get only those IDs which have CREDIT in Ledger
            var creditIds = _context.Ledger
                .Where(l => l.IDNo.HasValue
                    && admissionIds.Contains((long)l.IDNo.Value)
                    && l.TransactionType == "Credit"
                    && l.Credit > 0)
                .Select(l => (long)l.IDNo.Value)
                .Distinct()
                .ToList();

            // STEP 3: Final Admissions filter (ONLY credit students)
            var data = _context.Admissions
                .Where(a => creditIds.Contains(a.IDNo))
                .OrderByDescending(a => a.IDNo)
                .Select(a => new LedgerAdmissionViewModel
                {
                    IDNo = a.IDNo,
                    StudentName = a.StudentName,
                    FatherName = a.FatherName,
                    StudentMobileNo = a.StudentMobileNo,
                    Admission = a,

                    Enquiry = _context.Enquiries
                        .FirstOrDefault(e =>
                            e.StudentName == a.StudentName &&
                            e.FatherName == a.FatherName &&
                            e.MobileNumber == a.StudentMobileNo)
                        ?? new Enquiry()
                })
                .ToList();

            return View(data);
        }





        //[HttpGet]
        //public IActionResult List()
        //{
        //    var data = _context.Enquiries
        //        .OrderByDescending(e => e.EnquiryNo)               
        //        .ToList();

        //    return View(data);
        //}


        [HttpPost]
        public JsonResult AddCourse([FromBody] MasterCompanycourse model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.Course))
                    return Json(new { success = false, message = "Course cannot be empty" });

                if (string.IsNullOrWhiteSpace(model.Companies))
                    return Json(new { success = false, message = "Company name is required" });

                // Duplicate check: same company + same course
                bool exists = _context.MasterCoursesnew
                    .Any(x => x.Course == model.Course && x.Companies == model.Companies);

                if (exists)
                    return Json(new { success = false, message = "Course already exists for this company" });

                // Insert Record
                _context.Database.ExecuteSqlRaw(
                    @"INSERT INTO MasterCoursesnew (Companies, Course) 
              VALUES ({0}, {1})",
                    model.Companies, model.Course);

                return Json(new { success = true, message = "Course added successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        public IActionResult AdmissionForm(int? enquiryId)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Home");
            }

            ViewBag.UserRole = HttpContext.Session.GetString("UserRole") ?? "";

            // ========== Dropdowns ==========
            ViewBag.Companies = _context.MasterCompanies
           .Select(c => new SelectListItem { Value = c.CompanyName, Text = c.CompanyName })
           .Distinct().ToList(); 
            
            ViewBag.StudentCollege = _context.MasterStudentCollege
           .Select(c => new SelectListItem { Value = c.StudentCollege, Text = c.StudentCollege })
           .Distinct().ToList();


            ViewBag.Courses = _context.MasterCoursesnew
                .Select(c => new SelectListItem { Value = c.Course, Text = c.Course })
                .Distinct().ToList();

            ViewBag.Session = _context.MasterSession
                .Select(c => new SelectListItem { Value = c.Session, Text = c.Session })
                .Distinct().ToList();

            ViewBag.Qualification = _context.MasterStudentCourses
                .Select(c => new SelectListItem { Value = c.Course, Text = c.Course })
                .Distinct().ToList();

            ViewBag.Batch = _context.MasterTrainingBatch
                .Select(c => new SelectListItem { Value = c.TrainingBatch, Text = c.TrainingBatch })
                .Distinct().ToList();

            var normalizedBatches = _context.Admissions
                .Where(x => !string.IsNullOrWhiteSpace(x.TrainingBatch) &&
                            x.TrainingBatch != "0" &&
                            x.TrainingBatch != "Select")
                .Select(x => x.TrainingBatch.ToLower().Contains("month")
                    ? x.TrainingBatch.Substring(0, x.TrainingBatch.ToLower().IndexOf("month")) + "Months"
                    : x.TrainingBatch)
                .Distinct()
                .OrderBy(x => x)
                .Select(x => new SelectListItem { Value = x, Text = x })
                .ToList();

            ViewBag.TrainingBatch = normalizedBatches;

            ViewBag.Installments = _context.MasterInstallment
                .Select(i => new SelectListItem { Value = i.InstallmentName, Text = i.InstallmentName })
                .ToList();


            Admission model = new Admission();

            //  DECLARE OUTSIDE
            Admission existingAdmission = null;

            if (enquiryId.HasValue)
            {
                existingAdmission = _context.Admissions
                    .FirstOrDefault(a => a.EnquiryNo == enquiryId.Value);
            }

            if (existingAdmission != null)
            {
                model = existingAdmission;

                // ===== LOAD LEDGER =====
                var ledgerRows = _context.Ledger
                    .Where(l => l.IDNo == model.IDNo && l.TransactionType == "Debit")
                    .ToList();

                ViewBag.InstallmentsList = ledgerRows.Select(l => new InstallmentViewModel
                {
                    InstallmentName = l.InstallmentName,
                    InstallmentPaid = (l.Debit ?? 0).ToString(),
                    NextDateInstallment = l.NextDateInstallment
                }).ToList();

                model.Debit = ledgerRows.Sum(x => x.Debit ?? 0);

                // ===== LOAD IMAGE =====
                if (model.Image != null && model.Image.Length > 0)
                {
                    string imagePath = System.Text.Encoding.UTF8.GetString(model.Image);
                    ViewBag.StudentPhotoPath = imagePath;
                }

                return View(model);
            }

            //   2. ENQUIRY DETAILS LOAD (NEW ADMISSION)
            if (enquiryId.HasValue)
            {
                var enquiry = _context.Enquiries.FirstOrDefault(e => e.EnquiryNo == enquiryId.Value);
                if (enquiry != null)
                {
                    model.EnquiryNo = enquiryId;
                    model.StudentName = enquiry.StudentName;
                    model.FatherName = enquiry.FatherName;
                 
                    model.FatherMobileNo = enquiry.MobileNumber;
                    model.EmailID = enquiry.Email;
                    model.Qualification = enquiry.Course;
                    model.StudentMobileNo = enquiry.MobileNumber;
                    model.TrainingBatch = enquiry.TrainingDuration;
                    model.CorrespondanceAddress = enquiry.Address;
                    model.StudentCollegeName = enquiry.CollegeName;
                    //model.Qualification = enquiry.EduBackground;
                    model.StudentStatus = enquiry.TrainingType;
                    model.Gender = enquiry.Gender;
                    model.AdmissionDate = DateTime.Now;
                    model.Debit = enquiry.Amount_To_Pay;

                    // ------- Load Enquiry Image -------
                    if (!string.IsNullOrEmpty(enquiry.StudentPhotoPath))
                    {
                        ViewBag.StudentPhotoPath = enquiry.StudentPhotoPath;

                        var filePath = Path.Combine(
                            Directory.GetCurrentDirectory(),
                            "wwwroot",
                            enquiry.StudentPhotoPath.TrimStart('~', '/')
                        );

                        if (System.IO.File.Exists(filePath))
                        {
                            model.Image = System.IO.File.ReadAllBytes(filePath);
                        }
                    }
                }
            }

            //   3. GENERATE NEW ID ONLY IF NOT LOADED
            if (model.IDNo == 0)
            {
                long nextIdNo = 1;
                var maxId = _context.Admissions
                    .OrderByDescending(a => a.IDNo)
                    .Select(a => a.IDNo)
                    .FirstOrDefault();

                if (maxId > 0)
                    nextIdNo = maxId + 1;

                model.IDNo = nextIdNo;
            }
            // ===== FORCE SHOW StudentCollegeName EVEN IF NOT IN MASTER =====
            if (!string.IsNullOrEmpty(model.StudentCollegeName))
            {
                var collegeList = ViewBag.StudentCollege as List<SelectListItem>;

                if (collegeList != null)
                {
                    foreach (var item in collegeList)
                    {
                        item.Selected = item.Value == model.StudentCollegeName;
                    }

                    if (!collegeList.Any(x => x.Value == model.StudentCollegeName))
                    {
                        collegeList.Insert(0, new SelectListItem
                        {
                            Value = model.StudentCollegeName,
                            Text = model.StudentCollegeName,
                            Selected = true
                        });
                    }
                }

                ViewBag.StudentCollege = collegeList;
            }
            return View(model);
        }


    
        [HttpPost]
        public async Task<IActionResult> AdmissionForm(Admission model, Ledger modelledger, string command)
        {
            LoadDropdowns();
            string userRole = HttpContext.Session.GetString("UserRole") ?? "";
            var userId = HttpContext.Session.GetString("UserID");
            // ======================= FIND =======================
            if (command == "Find")
            {
                var admission = await _context.Admissions
                    .FirstOrDefaultAsync(a => a.IDNo == model.IDNo);
                var enquiry = await _context.Enquiries
      .FirstOrDefaultAsync(x => x.IDNo == model.IDNo.ToString());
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
                        var enquiry = await _context.Enquiries
      .FirstOrDefaultAsync(x => x.IDNo == model.IDNo.ToString());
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
                if ((userRole == "Supervisor" || userRole == "SecondSupervisor")
    && command == "Update")
                {
                    TempData["Error"] = "Supervisor is not allowed to update admissions.";
                    return RedirectToAction("AdmissionForm");
                }
                string capturedImage = Request.Form["CapturedImage"];
                string existingImageUrl = Request.Form["ExistingImage"];

                // *******************************************************************
                //      IMPORTANT FIX — CHECK INSTALLMENT TOTAL BEFORE ANY SAVE
                // *******************************************************************
                var installmentNames = Request.Form["InstallmentName"].ToList();
                var paidAmounts = Request.Form["PaidAmount"].ToList();
                var dueDates = Request.Form["DueNextDate"].ToList();

                decimal ledgerDebitAmount = 0;
                decimal.TryParse(Request.Form["txtDebit"], out ledgerDebitAmount);

                decimal totalInstallments = paidAmounts.Sum(x => decimal.TryParse(x, out var val) ? val : 0);

                if (totalInstallments != ledgerDebitAmount)
                {
                    TempData["Error"] = "Debit amount does not equal total of all installment amounts!";
                    return RedirectToAction("AdmissionForm"); //  No Admission Save
                }
                // *******************************************************************

                // ======================= ADMISSION SAVE START =======================
                var admission2 = await _context.Admissions.FirstOrDefaultAsync(a => a.IDNo == model.IDNo);
                var enquiry2 = await _context.Enquiries
      .FirstOrDefaultAsync(x => x.IDNo == model.IDNo.ToString());
                bool isNew = false;

                if (admission2 == null)
                {
                    isNew = true;
                    admission2 = new Admission { IDNo = model.IDNo };
                    _context.Admissions.Add(admission2);
                }

                // Only Admin or new record for Supervisor
                if ((userRole == "Supervisor" || userRole == "SecondSupervisor")
      && command == "Update")
                {
                    TempData["Error"] = "Supervisor is not allowed to update admissions.";
                    return RedirectToAction("AdmissionForm");
                }

                // Save all admission fields
                if (model.TrainingMode == "NA")
                {
                    model.Status = "NA";
                    admission2.TrainingMode = null;
                }
                else
                {
                    admission2.TrainingMode = model.TrainingMode ?? "";
                }
                admission2.EnquiryNo = model.EnquiryNo;
                admission2.Session = model.Session ?? "";
                admission2.CollegeName = model.CollegeName ?? "";
                admission2.StudentCollegeName = model.StudentCollegeName ?? "";
                admission2.CorrespondanceAddress = model.CorrespondanceAddress ?? "";
                admission2.Qualification = model.Qualification ?? "";
                admission2.Course = model.Course ?? "";
                admission2.UserID = userId;
                admission2.GroupName = model.GroupName ?? "";
                admission2.AdmissionDate = model.AdmissionDate;
                admission2.RigistationDate = DateTime.Today;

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

                // ======================= IMAGE HANDLE (SAVE LINK ONLY, NO BASE64) =======================

                // ======================= IMAGE HANDLE (SAVE FILE, NOT BASE64) =======================

                string imagePath = null;
                string uploadFolder = Path.Combine(_env.WebRootPath, "images");

                // folder ensure
                if (!Directory.Exists(uploadFolder))
                {
                    Directory.CreateDirectory(uploadFolder);
                }

                // ================= CASE 1: Camera base64 image =================
                if (!string.IsNullOrEmpty(capturedImage))
                {
                    if (capturedImage.Contains(","))
                        capturedImage = capturedImage.Split(',')[1];

                    byte[] imageBytes = Convert.FromBase64String(capturedImage);

                    string fileName = "camera_" + Guid.NewGuid() + ".png";
                    string fullPath = Path.Combine(uploadFolder, fileName);

                    await System.IO.File.WriteAllBytesAsync(fullPath, imageBytes);

                    // DB me sirf path jayega
                    imagePath = "/images/" + fileName;
                }
                // ================= CASE 2: Existing image URL =================
                else if (!string.IsNullOrEmpty(existingImageUrl))
                {
                    // URL ko as-it-is store karo (copy nahi karni)
                    imagePath = existingImageUrl;
                }

                // ================= SAVE PATH INTO DB (NO MODEL CHANGE) =================
                if (!string.IsNullOrEmpty(imagePath))
                {
                    admission2.Image = System.Text.Encoding.UTF8.GetBytes(imagePath);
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
                // ======================= ADMISSION SAVE END =======================


                // ======================= LEDGER SAVE (Admin/Supervisor) =======================
                if (userRole == "Admin" || userRole == "Supervisor" || userRole == "SecondSupervisor")
                {
                    // Remove previous debit rows
                    var oldLedgers = _context.Ledger
                        .Where(l => l.IDNo == model.IDNo && l.TransactionType == "Debit")
                        .ToList();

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
                            UserID = userId,
                            CollegeName = model.CollegeName,
                            //   DateEntry = DateTime.Now,
                            DateEntry = TimeZoneInfo.ConvertTimeFromUtc(
                                DateTime.UtcNow,
                                TimeZoneInfo.FindSystemTimeZoneById("India Standard Time")
                            ),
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
                    await SendToPabbly(admission2, enquiry2 ?? new Enquiry());
                    // Send data to Pabbly
                    //await SendToPabbly(admission2);
                }



                TempData["Message"] = isNew ? "Admission added successfully!" : "Admission updated successfully!";
                return RedirectToAction("AdmissionForm");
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
                        + "&StudentPhoto=" + (imageName?? "");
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

        [HttpPost]
        public JsonResult AddCompanies([FromBody] MasterCompany model)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(model.CompanyName))
                {
                    // Check if Companies already exists
                    bool exists = _context.MasterCompanies
                                         .Any(s => s.CompanyName == model.CompanyName);

                    if (exists)
                    {
                        return Json(new { success = false, message = "Company already exists" });
                    }

                    // Add new Companies
                    var newCompanies = new MasterCompany
                    {
                        CompanyName = model.CompanyName
                    };

                    _context.MasterCompanies.Add(newCompanies);
                    _context.SaveChanges();

                    return Json(new { success = true, message = "Company added successfully" });
                }
                return Json(new { success = false, message = "Company name cannot be empty" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error occurred: {ex.Message}" });
            }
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

        //[HttpPost]
        //public JsonResult AddCourse([FromBody] MasterCourses model)
        //{
        //    try
        //    {
        //        if (!string.IsNullOrWhiteSpace(model.Course))
        //        {
        //            bool exists = _context.MasterCourses
        //                .FromSqlRaw("SELECT * FROM MasterCourses")
        //                .Any(s => s.Course == model.Course);

        //            if (exists)
        //                return Json(new { success = false, message = "Course already exists" });

        //            //  Dummy data for all NOT NULL columns
        //            string semester = "N/A";
        //            string collegeName = "Default College";
        //            string batch = "Default Batch";
        //            int semesterId = 0; // default numeric value (since ID likely int)

        //            // Insert with all NOT NULL columns
        //            _context.Database.ExecuteSqlRaw(
        //                @"INSERT INTO MasterCourses 
        //              (Course, Semester, CollegeName, Batch, SemesterID)
        //              VALUES ({0}, {1}, {2}, {3}, {4})",
        //                model.Course, semester, collegeName, batch, semesterId);

        //            return Json(new { success = true, message = "Course added successfully" });
        //        }

        //        return Json(new { success = false, message = "Course name cannot be empty" });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, message = $"Error occurred: {ex.Message}" });
        //    }
        //}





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

        [HttpGet]
        public JsonResult GetCourses(string company)
        {
            var courses = _context.MasterCoursesnew
                .Where(x => x.Companies == company)
                .Select(x => x.Course)
                .ToList();

            return Json(courses);
        }
     


        [HttpGet]
        public IActionResult Counselor(int enquiryId)
        {
            var enquiry = _context.Enquiries.FirstOrDefault(e => e.EnquiryNo == enquiryId);

            if (enquiry == null)
            {
                TempData["ErrorMessage"] = "Enquiry not found!";
                return RedirectToAction("List");
            }

            // Split saved CoursesInterestedIn for multi-select
            if (!string.IsNullOrEmpty(enquiry.CoursesInterestedIn))
            {
                var courses = enquiry.CoursesInterestedIn.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                                         .Select(c => c.Trim())
                                                         .ToList();

                var knownCourses = new List<string>
                {
                    "AI Machine Learning and Deep Learning",
                    "Web Designing, Python, PHP, Java, Networking CCNA, C/C++, Android",
                    "Software Testing",
                    "MERN Stack",
                    "Digital Marketing",
                    "Other"
                };

                var others = courses.Except(knownCourses).ToList();
                if (others.Any())
                {
                    enquiry.SelectedCourses = courses.Where(c => knownCourses.Contains(c)).ToList();
                    enquiry.SelectedCourses.Add("Other");
                    ViewBag.OtherCourse = string.Join(", ", others);
                }
                else
                {
                    enquiry.SelectedCourses = courses;
                }
            }

            return View(enquiry);
        }

        [HttpPost]
        public IActionResult Counselor(Enquiry model, IFormFile? StudentPhoto, string[]? SelectedCourses, string? OtherCourse)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please fill all required fields correctly.";
                return View(model);
            }

            try
            {
                var enquiry = _context.Enquiries.FirstOrDefault(e => e.EnquiryNo == model.EnquiryNo);
                if (enquiry == null)
                {
                    TempData["ErrorMessage"] = "Record not found.";
                    return RedirectToAction("List");
                }

                // Update all normal fields
                enquiry.StudentName = model.StudentName;
                enquiry.FatherName = model.FatherName;
                enquiry.MobileNumber = model.MobileNumber;
                enquiry.WhatsAppNumber = model.WhatsAppNumber;
                enquiry.Email = model.Email;
                enquiry.PursingStatus = model.PursingStatus;
                enquiry.CollegeName = model.CollegeName;
                enquiry.Course = model.Course;
                enquiry.Batch = model.Batch;
                enquiry.TrainingDuration = model.TrainingDuration;
                enquiry.TrainingType = model.TrainingType;
                enquiry.Address = model.Address;
                enquiry.Category = model.Category;
                enquiry.EduBackground = model.EduBackground;
                enquiry.CoursesOpted = model.CoursesOpted;
                if (enquiry.Amount_To_Pay == null || enquiry.Amount_To_Pay == 0)
                {
                    enquiry.Amount_To_Pay = model.Amount_To_Pay;
                }
                enquiry.Feedback = model.Feedback;
               enquiry.Counselor = model.Counselor;
               enquiry.EnquiryHandledBy = model.EnquiryHandledBy;
                if (!enquiry.DateOfAdmission.HasValue)
                {
                    enquiry.DateOfAdmission = DateTime.Now;
                }

                enquiry.Registration = model.Registration;

                // FIX: SAVE CUSTOM "OTHER COURSE" INSTEAD OF "Other"
                if (SelectedCourses != null && SelectedCourses.Any())
                {
                    if (SelectedCourses.Contains("Other") && !string.IsNullOrEmpty(OtherCourse))
                    {
                        SelectedCourses = SelectedCourses
                            .Where(c => c != "Other")      // remove Other
                            .Append(OtherCourse)           // add actual textbox value
                            .ToArray();
                    }

                    enquiry.CoursesInterestedIn = string.Join(", ", SelectedCourses);
                }

                // Save updated photo
                if (StudentPhoto != null && StudentPhoto.Length > 0)
                {
                    string uploadFolder = Path.Combine(_env.WebRootPath, "images");
                    if (!Directory.Exists(uploadFolder))
                        Directory.CreateDirectory(uploadFolder);

                    string fileName = $"{Guid.NewGuid()}_{Path.GetFileName(StudentPhoto.FileName)}";
                    string filePath = Path.Combine(uploadFolder, fileName);

                    using (var fs = new FileStream(filePath, FileMode.Create))
                    {
                        StudentPhoto.CopyTo(fs);
                    }

                    enquiry.StudentPhotoPath = "/images/" + fileName;
                }

                _context.SaveChanges();
                TempData["SuccessMessage"] = "Enquiry updated successfully!";
                return RedirectToAction("List");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error while updating: " + ex.Message;
                return View(model);
            }
        }


    }
}


