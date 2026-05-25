using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ThinknextSoft
{
    public class TimeAccessFilter : IActionFilter
    {
        private TimeSpan GetIndianTime()
        {
            var indiaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            var indiaTime = TimeZoneInfo.ConvertTimeFromUtc(
                DateTime.UtcNow,
                indiaTimeZone
            );

            return indiaTime.TimeOfDay;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            TimeSpan now = GetIndianTime();

            TimeSpan start = new TimeSpan(8, 30, 0);   // 9 AM
            TimeSpan end = new TimeSpan(20, 0, 0);   // 6:45 PM

            bool isAllowed = now >= start && now <= end;

            if (!isAllowed)
            {
                var controller = context.RouteData.Values["controller"]?.ToString();
                var action = context.RouteData.Values["action"]?.ToString();

                if (controller != "Home" || action != "Login")
                {
                    context.Result = new RedirectToActionResult(
                        "AccessDenied",
                        "Home",
                        null
                    );
                }
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
        }
    }
}