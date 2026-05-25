using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ThinknextSoft.Controllers
{
    [Route("setup")]
    public class SetupController : Controller
    {
    //    private readonly List<AllowedClient> _allowed;
    //    private readonly IDataProtector _protector;
    //    private readonly string _cookieName;

    //    public SetupController(IConfiguration config, IOptions<List<AllowedClient>> allowedOptions, IDataProtectionProvider dp)
    //    {
    //        _allowed = allowedOptions.Value ?? new List<AllowedClient>();
    //        _cookieName = config["ClientAuthCookieName"] ?? "ClientAuth";
    //        _protector = dp.CreateProtector("ClientAuthProtector");
    //    }

    //    [HttpGet("")]
    //    public IActionResult Index() => View();

    //    [HttpPost("validate")]
    //    public IActionResult Validate(string token, string machineName)
    //    {
    //        var client = _allowed.FirstOrDefault(x =>
    //            x.Token.Equals(token.Trim(), StringComparison.OrdinalIgnoreCase) &&
    //            x.MachineName.Equals(machineName.Trim(), StringComparison.OrdinalIgnoreCase));

    //        if (client == null)
    //            return Unauthorized("Invalid token or machine name.");

    //        var payload = $"{client.Name}|{DateTime.UtcNow.AddDays(30):O}";
    //        var protectedPayload = _protector.Protect(payload);

    //        Response.Cookies.Append(_cookieName, protectedPayload, new CookieOptions
    //        {
    //            HttpOnly = true,
    //            Secure = false, // true if you use HTTPS
    //            SameSite = SameSiteMode.Strict,
    //            Expires = DateTimeOffset.UtcNow.AddDays(30)
    //        });

    //        return Redirect("/");
    //    }
    }
}
