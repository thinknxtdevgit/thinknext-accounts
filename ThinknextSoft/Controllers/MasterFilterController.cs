using Microsoft.AspNetCore.Mvc;
using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;
using ThinknextSoft.Dbcontext;
using ThinknextSoft.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace ThinknextSoft.Controllers
{
    [DynamicAuthorize]
    public class MasterFilterController : Controller
    {
        private readonly AppDbcontext _context;

        public MasterFilterController(AppDbcontext context)
        {
            _context = context;
        }

        // Action method named GetAdmissions (matches view name)
        public IActionResult GetAdmissions()
        {
           
            return View();  // This will render Views/MasterFilter/GetAdmissions.cshtml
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
        public IActionResult GetSession()
        {
            var Session = _context.MasterSession
                .OrderBy(x => x.Session)
                .Select(x => x.Session)
                .ToList();

            return Json(Session);
        }
        [HttpGet]
        public IActionResult GetTraningmodes()
        {
            var trainingModes = _context.Admissions
                .Where(x => !string.IsNullOrEmpty(x.TrainingMode)) // Filter out null or empty strings
                .OrderBy(x => x.TrainingMode)
                .Select(x => x.TrainingMode)
                .Distinct()  // optional: to get unique batch codes
                .ToList();

            return Json(trainingModes);
        }  [HttpGet]
        public IActionResult GetCourse()
        {
            var GetCourse = _context.MasterCoursesnew
                .Where(x => !string.IsNullOrEmpty(x.Course)) // Filter out null or empty strings
                .OrderBy(x => x.Course)
                .Select(x => x.Course)
                .Distinct()  // optional: to get unique batch codes
                .ToList();

            return Json(GetCourse);
        }
        [HttpGet]
        public IActionResult GetAdmissionsAjax(
     string session,
     DateTime? admissionStart,
     DateTime? admissionEnd,
     DateTime? registrationStart,
     DateTime? registrationEnd,
     string trainingMode,
     string batchCode,
     string course)
        {
            using var connection = new SqlConnection(_context.Database.GetConnectionString());

            session = string.IsNullOrEmpty(session) ? "All" : session;
            trainingMode = string.IsNullOrEmpty(trainingMode) ? "All" : trainingMode;
            batchCode = string.IsNullOrEmpty(batchCode) ? "All" : batchCode;
            course = string.IsNullOrEmpty(course) ? "All" : course;

            var parameters = new DynamicParameters();
            parameters.Add("@Session", session);
            parameters.Add("@AdmissionStart", admissionStart);
            parameters.Add("@AdmissionEnd", admissionEnd);
            parameters.Add("@RegistrationStart", registrationStart);
            parameters.Add("@RegistrationEnd", registrationEnd);
            parameters.Add("@TrainingMode", trainingMode);
            parameters.Add("@BatchCode", batchCode);
            parameters.Add("@Course", course);

            var admissions = connection.Query<Admission>(
                "sp_GetAdmissions_Fast",
                parameters,
                commandType: CommandType.StoredProcedure
            ).ToList();

            return Json(admissions);
        }








    }
}
