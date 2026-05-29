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
            DateTime targetDate = today.AddDays(-2);

            var students = await _context.Admissions
                .Where(x =>
                    x.AdmissionDate.HasValue &&
                    x.AdmissionDate.Value.Date == targetDate.Date &&
                    // Filter: Sirf wahi students dikhein jinka admission status abhi tak "Joined" nahi hua hai
                    (x.AdmissionStatus == null || x.AdmissionStatus != "Joined")
                )
                .OrderByDescending(x => x.IDNo)
                .Select(x => new
                {
                    x.StudentName,
                    x.IDNo,
                    x.Course,
                    x.StudentMobileNo
                })
                .ToListAsync();

            return Json(students);
        }

        [HttpPost]
        public IActionResult UpdateAdmissionStatus(long idNo, string status, DateTime? newDate)
        {
            try
            {
                var student = _context.Admissions.FirstOrDefault(x => x.IDNo == idNo);

                if (student != null)
                {
                    if (status == "Rescheduled" && newDate.HasValue)
                    {
                        // Proof ke liye: Purani date ko hum ek text string bana kar store kar lete hain
                        string originalDateStr = student.AdmissionDate.HasValue
                            ? student.AdmissionDate.Value.ToString("yyyy-MM-dd")
                            : "N/A";

                        // Aapke model ke existing text column 'GroupName' mein proof save kar rahe hain
                        student.GroupName = $"Rescheduled. Original Date was: {originalDateStr}";

                        // Ab main AdmissionDate ko hi badal kar new pick ki hui date set kar rahe hain
                        student.AdmissionDate = newDate.Value;

                        // Status ko "Rescheduled" ya NULL hi rehne dein taaki us date par dubara alert aaye
                        // Agar aap status NULL rakhenge, toh pichli date se record hat jayega aur nayi date par automatic dikhega
                        student.AdmissionStatus = null;
                    }
                    else
                    {
                        // "Joined" ya "Not Joined" ke liye status save karein
                        student.AdmissionStatus = status;
                    }

                    _context.SaveChanges();
                    return Json(new { success = true, message = "Status updated successfully!" });
                }

                return Json(new { success = false, message = "Student not found." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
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

