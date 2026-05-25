using Microsoft.AspNetCore.Mvc;
using ThinknextSoft.Dbcontext;
using ThinknextSoft.Models;
using System.IO;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace ThinknextSoft.Controllers
{
    public class EnquiryController : Controller
    {
        private readonly AppDbcontext _context;
        private readonly IWebHostEnvironment _env;

        public EnquiryController(AppDbcontext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: Create Enquiry Page
        public IActionResult Create()
        {
            return View();
        }  public IActionResult Createtest()
        {
            return View();
        }



        ////[HttpPost]
        ////public IActionResult Create(Enquiry model, string CapturedImage, string[] SelectedCourses, string? OtherCourse, string? OtherEduBackground)
        ////{

        ////    try
        ////    {
        ////        // Handle Courses
        ////        if (SelectedCourses != null && SelectedCourses.Any())
        ////        {
        ////            if (SelectedCourses.Contains("Other") && !string.IsNullOrEmpty(OtherCourse))
        ////            {
        ////                SelectedCourses = SelectedCourses
        ////                    .Where(c => c != "Other")
        ////                    .Append(OtherCourse)
        ////                    .ToArray();
        ////            }

        ////            model.CoursesInterestedIn = string.Join(", ", SelectedCourses);
        ////        }

        ////        // Education Background
        ////        if (model.EduBackground == "Not Applicable" && !string.IsNullOrEmpty(OtherEduBackground))
        ////        {
        ////            model.EduBackground = OtherEduBackground;
        ////        }

        ////        // CAMERA IMAGE SAVE
        ////        if (!string.IsNullOrEmpty(CapturedImage))
        ////        {
        ////            // Base64 string contains "data:image/png;base64,...."
        ////            var base64Data = CapturedImage.Split(',')[1];
        ////            byte[] imageBytes = Convert.FromBase64String(base64Data);

        ////            string uploadFolder = Path.Combine(_env.WebRootPath, "images");
        ////            if (!Directory.Exists(uploadFolder))
        ////                Directory.CreateDirectory(uploadFolder);

        ////            string fileName = $"camera_{Guid.NewGuid()}.png";
        ////            string filePath = Path.Combine(uploadFolder, fileName);

        ////            System.IO.File.WriteAllBytes(filePath, imageBytes);

        ////            // Save Path in DB
        ////            model.StudentPhotoPath = "/images/" + fileName;
        ////        }

        ////        // Save model to DB
        ////        _context.Enquiries.Add(model);
        ////        _context.SaveChanges();

        ////        TempData["SuccessMessage"] = "Enquiry saved successfully!";
        ////        return RedirectToAction("Create");
        ////    }
        ////    catch (Exception ex)
        ////    {
        ////        TempData["ErrorMessage"] = $"Error while saving: {ex.Message}";
        ////        return View(model);
        ////    }
        ////}
        [HttpPost]
        public async Task<IActionResult> Create(
            Enquiry model,
            string CapturedImage,
            string[] SelectedCourses,
            string? OtherCourse,
            string? OtherEduBackground)
        {
            try
            {
                // ----------  COURSES (MULTI SELECT + OTHER) ----------
                if (SelectedCourses != null && SelectedCourses.Length > 0)
                {
                    if (SelectedCourses.Contains("Other") && !string.IsNullOrEmpty(OtherCourse))
                    {
                        SelectedCourses = SelectedCourses
                                            .Where(c => c != "Other")
                                            .Append(OtherCourse)
                                            .ToArray();
                    }

                    model.CoursesInterestedIn = string.Join(", ", SelectedCourses);
                }

                // ----------  EDUCATION BACKGROUND ----------
                if (model.EduBackground == "Not Applicable" && !string.IsNullOrEmpty(OtherEduBackground))
                {
                    model.EduBackground = OtherEduBackground;
                }

                // ----------  SAVE CAMERA IMAGE ----------
                if (!string.IsNullOrEmpty(CapturedImage))
                {
                    var base64Data = CapturedImage.Split(',')[1];
                    byte[] imageBytes = Convert.FromBase64String(base64Data);

                    string uploadFolder = Path.Combine(_env.WebRootPath, "images");
                    if (!Directory.Exists(uploadFolder))
                        Directory.CreateDirectory(uploadFolder);

                    string fileName = $"camera_{Guid.NewGuid()}.png";
                    string filePath = Path.Combine(uploadFolder, fileName);

                    System.IO.File.WriteAllBytes(filePath, imageBytes);

                    model.StudentPhotoPath = "/images/" + fileName;
                }

                // ----------  SAVE TO DATABASE ----------
                _context.Enquiries.Add(model);
                _context.SaveChanges();


                // ----------  SEND DATA TO GOOGLE SHEET ----------
                string googleUrl = "https://script.google.com/macros/s/AKfycbz_Qgdfj-G5cvp817w9Kuze9MIkX-onLMkDK7WuVOE4NUCVTXP94Tglz0YFlEgo-CM0kA/exec";

                // --------------- NEW UPDATED OBJECT ---------------
                // C# se Google Sheet ko correct date/time bhejne ke liye
                var sheetData = new
                {
                    Date = DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt"),   //  NEW LINE ADDED

                    model.StudentName,
                    model.FatherName,
                    model.MobileNumber,
                    model.WhatsAppNumber,
                    model.Email,
                    model.PursingStatus,
                    model.CollegeName,
                    model.Course,
                    model.Batch,
                    model.TrainingDuration,
                    model.TrainingType,
                    model.CoursesInterestedIn,
                    model.Address,
                    model.Category,
                    model.EduBackground,
                    model.CoursesOpted,
                    model.Amount_To_Pay,
                    model.Feedback,
                    model.Counselor,
                    model.EnquiryHandledBy,
                    model.DateOfAdmission,
                    model.Registration,
                    model.StudentPhotoPath
                };

                string json = JsonSerializer.Serialize(sheetData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                using (var client = new HttpClient())
                {
                    var response = await client.PostAsync(googleUrl, content);
                    var result = await response.Content.ReadAsStringAsync();
                    Console.WriteLine(result);
                }

                TempData["SuccessMessage"] = "Enquiry saved to Database + Google Sheet!";
                return RedirectToAction("Create");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error: " + ex.Message;
                return View(model);
            }
        }








        //[HttpPost]
        //public IActionResult Create(Enquiry model, IFormFile StudentPhoto, string[] SelectedCourses, string? OtherCourse, string? OtherEduBackground)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        TempData["ErrorMessage"] = "Please fill all required fields correctly.";
        //        return View(model);
        //    }

        //    try
        //    {
        //        //  Handle CoursesInterestedIn (with Other)
        //        if (SelectedCourses != null && SelectedCourses.Any())
        //        {
        //            if (SelectedCourses.Contains("Other") && !string.IsNullOrEmpty(OtherCourse))
        //            {
        //                SelectedCourses = SelectedCourses
        //                    .Where(c => c != "Other")
        //                    .Append(OtherCourse)
        //                    .ToArray();
        //            }

        //            model.CoursesInterestedIn = string.Join(", ", SelectedCourses);
        //        }

        //        //  Handle Education Background custom value
        //        if (model.EduBackground == "Not Applicable" && !string.IsNullOrEmpty(OtherEduBackground))
        //        {
        //            model.EduBackground = OtherEduBackground;
        //        }

        //        // Save Student Photo
        //        if (StudentPhoto != null && StudentPhoto.Length > 0)
        //        {
        //            string uploadFolder = Path.Combine(_env.WebRootPath, "images");
        //            if (!Directory.Exists(uploadFolder))
        //                Directory.CreateDirectory(uploadFolder);

        //            string fileName = $"{Guid.NewGuid()}_{Path.GetFileName(StudentPhoto.FileName)}";
        //            string filePath = Path.Combine(uploadFolder, fileName);

        //            using (var fs = new FileStream(filePath, FileMode.Create))
        //            {
        //                StudentPhoto.CopyTo(fs);
        //            }

        //            model.StudentPhotoPath = "/images/" + fileName;
        //        }

        //        //  Save to DB
        //        _context.Enquiries.Add(model);
        //        _context.SaveChanges();

        //        TempData["SuccessMessage"] = "Enquiry saved successfully!";
        //        return RedirectToAction("List");
        //    }
        //    catch (Exception ex)
        //    {
        //        TempData["ErrorMessage"] = $"Error while saving: {ex.Message}";
        //        return View(model);
        //    }
        //}



        // GET: List of Enquiries
      

    }
}
