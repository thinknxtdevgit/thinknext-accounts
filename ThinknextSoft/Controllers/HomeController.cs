using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using ThinknextSoft.Dbcontext;
using ThinknextSoft.Models;

namespace ThinknextSoft.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbcontext _context;

        public HomeController(AppDbcontext context)
        {
            _context = context;
        }
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }


        [HttpGet]
        public async Task<IActionResult> GetAdmissionAlerts()
        {
            DateTime today = DateTime.Today;
            DateTime endDate = today.AddDays(2);

            // Fetch only required fields of Admissions to avoid loading heavy columns (e.g. Image)
            var admissionsData = await _context.Admissions
                .Select(x => new
                {
                    x.GroupName,
                    x.AdmissionDate,
                    x.AdmissionStatus,
                    x.StudentName,
                    x.FatherName,
                    x.EmailID,
                    x.StudentMobileNo,
                    x.IDNo,
                    x.Course,
                    x.TrainingMode,
                    x.TrainingBatch,
                    x.BatchTiming
                })
                .ToListAsync();

            var filteredStudents = admissionsData
                .Select(x =>
                {
                    DateTime finalDate;
                    DateTime? maxGroupDate = null;

                    if (!string.IsNullOrWhiteSpace(x.GroupName))
                    {
                        var dates = x.GroupName
                            .Split(',')
                            .Select(d => DateTime.Parse(d.Trim()))
                            .ToList();

                        maxGroupDate = dates.Max();
                        finalDate = maxGroupDate.Value;
                    }
                    else
                    {
                        if (!x.AdmissionDate.HasValue)
                            return null;

                        finalDate = x.AdmissionDate.Value;
                    }

                    bool validStatus =
                        string.IsNullOrWhiteSpace(x.AdmissionStatus)
                        || (x.AdmissionStatus != "Joined" && x.AdmissionStatus != "Not Joined");

                    if (!(finalDate.Date > today && finalDate.Date <= endDate && validStatus))
                        return null;

                    return x;
                })
                .Where(x => x != null)
                .OrderByDescending(x => x.IDNo)
                .ToList();

            // Fetch only required fields of Enquiries matching candidate names and mobile numbers
            var studentNames = filteredStudents.Select(s => s.StudentName).Where(n => n != null).ToList();
            var mobileNumbers = filteredStudents.Select(s => s.StudentMobileNo).Where(m => m != null).ToList();

            var enquiries = await _context.Enquiries
                .Where(e => studentNames.Contains(e.StudentName) && mobileNumbers.Contains(e.MobileNumber))
                .Select(e => new
                {
                    e.StudentName,
                    e.FatherName,
                    e.Email,
                    e.MobileNumber,
                    e.PursingStatus
                })
                .ToListAsync();

            var finalAlerts = filteredStudents.Select(x =>
            {
                DateTime? maxGroupDate = null;
                if (!string.IsNullOrWhiteSpace(x.GroupName))
                {
                    var dates = x.GroupName
                        .Split(',')
                        .Select(d => DateTime.Parse(d.Trim()))
                        .ToList();
                    maxGroupDate = dates.Max();
                }

                var match = enquiries.FirstOrDefault(e =>
                    string.Equals(e.StudentName?.Trim(), x.StudentName?.Trim(), StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(e.FatherName?.Trim(), x.FatherName?.Trim(), StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(e.Email?.Trim(), x.EmailID?.Trim(), StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(e.MobileNumber?.Trim(), x.StudentMobileNo?.Trim(), StringComparison.OrdinalIgnoreCase));

                return new
                {
                    x.StudentName,
                    x.IDNo,
                    x.Course,
                    x.StudentMobileNo,
                    x.AdmissionStatus,

                    AdmissionDate =
                        maxGroupDate.HasValue
                            ? maxGroupDate.Value.ToString("yyyy-MM-dd")
                            : (x.AdmissionDate.HasValue
                                ? x.AdmissionDate.Value.ToString("yyyy-MM-dd")
                                : "N/A"),

                    x.TrainingMode,
                    x.GroupName,
                    x.TrainingBatch,
                    x.BatchTiming,
                    PursingStatus = match?.PursingStatus ?? "N/A"
                };
            }).ToList();

            return Json(finalAlerts);
        }

        [HttpPost]
        public IActionResult UpdateAdmissionStatus(long idNo, string status, DateTime? newDate)
        {
            try
            {
                var student = _context.Admissions
                    .FirstOrDefault(x => x.IDNo == idNo);

                if (student != null)
                {
                    if (status == "Rescheduled" && newDate.HasValue)
                    {
                        string formattedDate =
                            newDate.Value.ToString("yyyy-MM-dd HH:mm:ss");

                        string existingDates =
                            Convert.ToString(student.GroupName);

                        // First reschedule
                        if (string.IsNullOrWhiteSpace(existingDates))
                        {
                            student.GroupName = formattedDate;
                        }
                        else
                        {
                            // Append new date
                            student.GroupName =
                                existingDates + "," + formattedDate;
                        }

                        student.AdmissionStatus = "Rescheduled";
                    }
                    else
                    {
                        student.AdmissionStatus = status;
                    }

                    _context.SaveChanges();

                    return Json(new
                    {
                        success = true,
                        message = "Updated successfully"
                    });
                }

                return Json(new
                {
                    success = false,
                    message = "Student not found"
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }






        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Login(long username, string password)
        {
            var user = await _context.UserMaster
                .FirstOrDefaultAsync(u => u.UserName == username && u.Password == password);

            if (user == null)
            {
                ViewBag.Message = "Invalid credentials!";
                return View();
            }

            // ================= COOKIE AUTH =================
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.UserName.ToString()),
                new Claim(ClaimTypes.Role, user.Role ?? "")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal
            );

            // ================= SESSION =================
            HttpContext.Session.SetString("UserID", user.UserName.ToString());
            HttpContext.Session.SetString("UserRole", user.Role ?? "");
            HttpContext.Session.SetString("CollegeName", user.CollegeName ?? "");
            HttpContext.Session.SetString("LoginType", user.LoginType ?? "");
            HttpContext.Session.SetString("ShowAdmissionPopup", "true");
            await HttpContext.Session.CommitAsync();

            // ================= DB BASED REDIRECT (NO IF ELSE) =================
            var redirect = await _context.RoleRedirect
                .FirstOrDefaultAsync(x => x.RoleName == user.Role);

            if (redirect != null)
            {
                return RedirectToAction(redirect.ActionName, redirect.ControllerName);
            }

            // fallback
            return RedirectToAction("Login", "Home");
        }



        [HttpGet]
        public IActionResult ShouldShowAdmissionPopup()
        {
            var showPopup = HttpContext.Session.GetString("ShowAdmissionPopup");

            if (showPopup == "true")
            {
                HttpContext.Session.SetString("ShowAdmissionPopup", "false");

                return Json(new
                {
                    show = true
                });
            }

            return Json(new
            {
                show = false
            });
        }
        public IActionResult AccessDenied()
        {
            return View();
        }

        [AllowAnonymous]

        public async Task<IActionResult> Logout()
        {
            var userId = HttpContext.Session.GetString("UserID");

            if (!string.IsNullOrEmpty(userId))
            {
                var user = _context.UserMaster
                    .FirstOrDefault(u => u.UserName.ToString() == userId);

                if (user != null)
                {
                    user.IsLoggedIn = false;
                    user.SessionId = null;
                    _context.SaveChanges();
                }
            }

            //  MOST IMPORTANT LINE
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            HttpContext.Session.Clear();

            return RedirectToAction("Login", "Home");
        }


        public IActionResult AdmissionForm()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(UserMaster model)
        {

            // Check if username or email already exists
            bool userExists = await _context.UserMaster
                .AnyAsync(u => u.UserName == model.UserName || u.Email == model.Email);

            if (userExists)
            {
                ViewBag.Message = "User already exists!";
                return View(model);
            }

            // Set default values
            model.Role = "Parent";

            model.IsLoggedIn = false;
            model.SessionId = null;

            model.Role = "Parent";
            model.LoginType = "Web";
            model.ApplicationType = "Parent";
            model.ApplicationName = "Smart Campus";
            model.CollegeName = "TH College Name";
            model.RightsLevel = "User";
            model.IsLoggedIn = false;
            model.SessionId = null;
            model.RememberPSW = null;
            _context.UserMaster.Add(model);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Registration successful! Please login.";
            return RedirectToAction("Login");


        }

        public IActionResult Error()
        {
            return View();
        }









        // ===================== FORGOT PASSWORD =======================

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(long username)
        {
            var user = await _context.UserMaster
                .FirstOrDefaultAsync(x => x.UserName == username);

            if (user == null)
            {
                ViewBag.Message = "Username not found!";
                return View();
            }

            // FIX: Convert to string (TempData cannot serialize long)
            TempData["UserName"] = username.ToString();

            return RedirectToAction("ResetPassword");
        }

        // ===================== RESET PASSWORD =======================

        [HttpGet]
        public IActionResult ResetPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(string username, string newPassword)
        {
            long userId = long.Parse(username);

            var user = await _context.UserMaster
                .FirstOrDefaultAsync(x => x.UserName == userId);

            if (user == null)
            {
                ViewBag.Message = "User not found!";
                return View();
            }

            user.Password = newPassword;
            await _context.SaveChangesAsync();

            TempData["Message"] = "Password updated successfully!";
            return RedirectToAction("Login");
        }
    }



}

