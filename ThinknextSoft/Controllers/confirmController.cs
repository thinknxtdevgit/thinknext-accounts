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
                CoursesInterestedIn,
                TrainingDuration,
                JoiningLetterDate
            FROM Enquiries
            WHERE ISNULL(EmailSent,0)=0 order by EnquiryNo desc
            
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
                        Course = dr["CoursesInterestedIn"]?.ToString(),
                        Duration = dr["TrainingDuration"]?.ToString(),
                        JoiningDate = dr["JoiningLetterDate"] == DBNull.Value
                            ? DateTime.MinValue
                            : Convert.ToDateTime(dr["JoiningLetterDate"])
                    });
                }
            }

            return Ok(students);
        }

        [HttpPost("updatestudent")]
        public IActionResult UpdateStudent(
    [FromBody] UpdateStudentDto model)
        {
            try
            {
                using (SqlConnection conn =
                       new SqlConnection(_connectionString))
                {
                    conn.Open();

                    SqlCommand cmd = new SqlCommand(@"
                UPDATE Enquiries
                SET
                    StudentName = @StudentName,
                    Email = @Email,
                    CoursesOpted = @Course,
                    JoiningLetterDate = @JoiningDate
                WHERE EnquiryNo = @Id
            ", conn);

                    cmd.Parameters.AddWithValue(
                        "@StudentName",
                        model.StudentName ?? "");

                    cmd.Parameters.AddWithValue(
                        "@Email",
                        model.EmailId ?? "");

                    cmd.Parameters.AddWithValue(
                        "@Course",
                        model.Course ?? "");

                    cmd.Parameters.AddWithValue(
                        "@JoiningDate",
                        model.JoiningDate);

                    cmd.Parameters.AddWithValue(
                        "@Id",
                        model.Id);

                    cmd.ExecuteNonQuery();
                }

                return Ok(new
                {
                    success = true,
                    message = "Updated Successfully"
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
                    await conn.OpenAsync();

                    using SqlCommand cmd = new SqlCommand(@"
                SELECT Email, StudentName
                FROM Enquiries
                WHERE EnquiryNo = @Id", conn);

                    cmd.Parameters.AddWithValue("@Id", id);

                    using SqlDataReader dr = await cmd.ExecuteReaderAsync();

                    if (await dr.ReadAsync())
                    {
                        email = dr["Email"]?.ToString();
                        studentName = dr["StudentName"]?.ToString();
                    }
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

We are pleased to inform you that your confirmation letter has been issued. Please find the attached confirmation letter for your reference.

<br/><br/>

If you have any questions or need further assistance, please feel free to contact us at 7837402000.

<br/><br/>

We wish you all the best in your future endeavors.

<br/><br/>

Best Regards,
<br/>
HR Department
<br/>
ThinkNEXT Systems Private Limited
";

                // PDF memory me copy kar lo
                byte[] pdfBytes;
                using (var ms = new MemoryStream())
                {
                    await pdfFile.CopyToAsync(ms);
                    pdfBytes = ms.ToArray();
                }

                // Background email send
                _ = Task.Run(async () =>
                {
                    try
                    {
                        using var stream = new MemoryStream(pdfBytes);

                        await _emailService.SendEmailWithAttachmentAsync(
                            email,
                            "Confirmation Letter",
                            body,
                            stream,
                            pdfFile.FileName);

                        using SqlConnection conn = new SqlConnection(_connectionString);
                        await conn.OpenAsync();

                        using SqlCommand updateCmd = new SqlCommand(@"
                    UPDATE Enquiries
                    SET EmailSent = 1
                    WHERE EnquiryNo = @Id", conn);

                        updateCmd.Parameters.AddWithValue("@Id", id);

                        await updateCmd.ExecuteNonQueryAsync();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.ToString());
                    }
                });

                return Ok(new
                {
                    success = true,
                    message = "Email queued successfully."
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