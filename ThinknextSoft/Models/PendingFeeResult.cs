namespace ThinknextSoft.Models
{
    public class PendingFeeResult
    {

        //[HttpPost]
        //public async Task<IActionResult> Login(long username, string password)
        //{

        //    var user = await _context.UserMaster.FirstOrDefaultAsync(u => u.UserName == username && u.Password == password);

        //    if (user == null)
        //    {
        //        ViewBag.Message = "Invalid credentials!";
        //        return View();
        //    }

        //    string? cookieSessionId = HttpContext.Request.Cookies["UserSessionId"];

        //    if (user.IsLoggedIn)
        //    {
        //        if (user.SessionId != cookieSessionId)
        //        {
        //            ViewBag.Message = "User already logged in from another device. Please logout first.";
        //            return View();
        //        }
        //    }

        //    // Generate new session ID
        //    string newSessionId = Guid.NewGuid().ToString();

        //    // Set custom login cookie
        //    HttpContext.Response.Cookies.Append("UserSessionId", newSessionId, new CookieOptions
        //    {
        //        Expires = DateTimeOffset.Now.AddDays(1),
        //        HttpOnly = true,
        //        IsEssential = true,
        //        Secure = false, 
        //        SameSite = SameSiteMode.Lax
        //    });

        //    // Update user status
        //    user.IsLoggedIn = true;
        //    user.SessionId = newSessionId;
        //    await _context.SaveChangesAsync();

        //    // Store in session
        //    HttpContext.Session.SetString("UserID", user.UserName.ToString());

        //    return RedirectToAction("AdmissionForm", "Admission");
        //}

    }
}
