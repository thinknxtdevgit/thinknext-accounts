using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using ThinknextSoft.Models;
using ThinknextSoft.Services;

namespace ThinknextSoft.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] 
    public class confirmApiController : ControllerBase
    {
        private readonly string _connectionString;
        private readonly EmailService _emailService;
        public confirmApiController(IConfiguration configuration, EmailService emailService)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection"); _emailService = emailService;
        }

        [HttpPost("submitadmission")]
        public IActionResult SubmitAdmission([FromBody] StudentAdmissionDto model)
        {
           

            if (model == null)
            {
                return BadRequest(new { success = false, message = "Invalid data received." });
            }

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_InsertStudentAdmission", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@StudentName", model.StudentName);
                    cmd.Parameters.AddWithValue("@FatherName", model.FatherName); cmd.Parameters.AddWithValue("@EmailId", model.EmailId);
                    cmd.Parameters.AddWithValue("@JoiningDate", model.JoiningDate);
                    cmd.Parameters.AddWithValue("@Duration", model.Duration);
                    cmd.Parameters.AddWithValue("@Course", model.Course);

                    try
                    {
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            return Ok(new { success = true, message = "Employer details saved successfully!" });
                        }
                        else
                        {
                            return StatusCode(500, new { success = false, message = "Failed to save details." });
                        }
                    }
                    catch (SqlException ex)
                    {
                        return StatusCode(500, new { success = false, message = "Database error: " + ex.Message });
                    }
                }
            }
        }

        [HttpGet("pendingstudents")]
        public IActionResult PendingStudents()
        {
            List<StudentAdmissionDto> students = new();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand(@"
            SELECT
                EnquiryNo,
                StudentName,
                FatherName,
                MobileNumber,
                Email,
                CoursesOpted,
                TrainingDuration,
                JoiningLetterDate
            FROM Enquiries
            WHERE ISNULL(EmailSent,0)=0
            AND Email IS NOT NULL
            AND Email <> ''
        ", conn);

                conn.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    students.Add(new StudentAdmissionDto
                    {
                        Id = Convert.ToInt32(dr["EnquiryNo"]),
                        StudentName = dr["StudentName"]?.ToString(),
                        FatherName = dr["FatherName"]?.ToString(),
                        MobileNumber = dr["MobileNumber"]?.ToString(),
                        EmailId = dr["Email"]?.ToString(),
                        Course = dr["CoursesOpted"]?.ToString(),
                        Duration = dr["TrainingDuration"]?.ToString(),
                        JoiningDate = dr["JoiningLetterDate"] == DBNull.Value
                            ? DateTime.MinValue
                            : Convert.ToDateTime(dr["JoiningLetterDate"])
                    });
                }
            }

            return Ok(students);
        }

        [HttpPost("sendemail")]
        public async Task<IActionResult> SendEmail(
     [FromForm] int id,
     [FromForm] IFormFile pdfFile)
        {
            try
            {
                string email = "";
                string studentName = "";

                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();

                    SqlCommand cmd = new SqlCommand(@"
                SELECT Email, StudentName
                FROM Enquiries
                WHERE EnquiryNo = @Id
            ", conn);

                    cmd.Parameters.AddWithValue("@Id", id);

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        email = dr["Email"]?.ToString();
                        studentName = dr["StudentName"]?.ToString();
                    }

                    dr.Close();
                }

                if (string.IsNullOrWhiteSpace(email))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Student email not found."
                    });
                }

                string body = $@"
            Dear {studentName},

            <br/><br/>

            Greetings from ThinkNEXT Systems Private Limited.

            <br/><br/>

            We are pleased to inform you that your Confirmation Letter has been approved.

            <br/><br/>

            Please find the attached Confirmation Letter PDF for your reference.

            <br/><br/>

            Best Regards,
            <br/>
            HR Department
            <br/>
            ThinkNEXT Systems Private Limited
        ";

                await _emailService.SendEmailWithAttachmentAsync(
                    email,
                    "Confirmation Letter",
                    body,
                    pdfFile.OpenReadStream(),
                    pdfFile.FileName);

                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();

                    SqlCommand updateCmd = new SqlCommand(@"
                UPDATE Enquiries
                SET EmailSent = 1
                WHERE EnquiryNo = @Id
            ", conn);

                    updateCmd.Parameters.AddWithValue("@Id", id);

                    updateCmd.ExecuteNonQuery();
                }

                return Ok(new
                {
                    success = true,
                    message = "Email sent successfully."
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
    }
}