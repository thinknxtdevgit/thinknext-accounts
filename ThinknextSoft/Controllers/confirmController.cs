using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using ThinknextSoft.Models;

namespace ThinknextSoft.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] 
    public class StudentApiController : ControllerBase
    {
        private readonly string _connectionString;

        public StudentApiController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        [HttpPost("submit-admission")]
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
                    cmd.Parameters.AddWithValue("@FatherName", model.FatherName);
                    cmd.Parameters.AddWithValue("@JoiningDate", model.JoiningDate);
                    cmd.Parameters.AddWithValue("@Duration", model.Duration);
                    cmd.Parameters.AddWithValue("@Course", model.Course);

                    try
                    {
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            return Ok(new { success = true, message = "Student admission details saved successfully!" });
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
    }
}