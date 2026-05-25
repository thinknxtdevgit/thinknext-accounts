using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using ThinknextSoft.Models;

namespace ThinknextSoft.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CertificateStudentController : Controller
    {
        private readonly IConfiguration _config;

        public CertificateStudentController(IConfiguration config)
        {
            _config = config;
        }

        // ================= MVC PAGE =================

        [HttpGet("/certificatestudent/certificate")]
        public IActionResult Certificate()
        {
            return View();
        }

        // ================= GENERATE ID =================

        [HttpGet("generateid")]
        public IActionResult GenerateId()
        {
            try
            {
                string id = GenerateID();

                while (CheckCertificateExists(id))
                {
                    id = GenerateID();
                }

                return Ok(id);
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

        // ================= SAVE =================

        [HttpPost("save")]
        public IActionResult Save([FromBody] CertificateStudent model)
        {
            try
            {
                if (model == null)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Model is null"
                    });
                }

                // ================= VALIDATION =================

                if (string.IsNullOrEmpty(model.ModeOFTraining) ||
                    model.ModeOFTraining == "Select")
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Please Select Mode Of Training"
                    });
                }

                if (string.IsNullOrEmpty(model.StudentName))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Please Enter Student Name"
                    });
                }

                if (string.IsNullOrEmpty(model.Course))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Please Enter Course"
                    });
                }

                string connStr =
                    _config.GetConnectionString("defaultconnection");

                if (string.IsNullOrEmpty(connStr))
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Connection String Not Found"
                    });
                }

                using SqlConnection con =
                    new SqlConnection(connStr);

                con.Open();

                // ================= CHECK CERTIFICATE ID =================

                string checkCertificateSql = @"
                    SELECT COUNT(*) 
                    FROM CertificateNew 
                    WHERE CertificateId = @CertificateId";

                SqlCommand checkCertificateCmd =
                    new SqlCommand(checkCertificateSql, con);

                checkCertificateCmd.Parameters.AddWithValue(
                    "@CertificateId",
                    model.CertificateId);

                int certificateExists =
                    Convert.ToInt32(
                        checkCertificateCmd.ExecuteScalar());

                if (certificateExists > 0)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Certificate ID already exists"
                    });
                }

                // ================= CHECK IDNO =================

                string checkIdnoSql = @"
                    SELECT COUNT(*) 
                    FROM CertificateNew 
                    WHERE Idno = @Idno";

                SqlCommand checkIdnoCmd =
                    new SqlCommand(checkIdnoSql, con);

                checkIdnoCmd.Parameters.AddWithValue(
                    "@Idno",
                    model.Idno ?? "");

                int idnoExists =
                    Convert.ToInt32(
                        checkIdnoCmd.ExecuteScalar());

                if (idnoExists > 0)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Idno already exists"
                    });
                }

                // ================= INSERT =================

                string sql = @"
                INSERT INTO CertificateNew
                (
                    Idno,
                    CertificateId,
                    StudentName,
                    FatherName,
                    ProjectName,
                    TrainingFrom,
                    TrainingTo,
                    DateOfIssue,
                    Course,
                    ModeOFTraining,
                    DateEntry
                )
                VALUES
                (
                    @Idno,
                    @CertificateId,
                    @StudentName,
                    @FatherName,
                    @ProjectName,
                    @TrainingFrom,
                    @TrainingTo,
                    @DateOfIssue,
                    @Course,
                    @ModeOFTraining,
                    @DateEntry
                )";

                SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue(
                    "@Idno",
                    model.Idno ?? "");

                cmd.Parameters.AddWithValue(
                    "@CertificateId",
                    model.CertificateId);

                cmd.Parameters.AddWithValue(
                    "@StudentName",
                    model.StudentName ?? "");

                cmd.Parameters.AddWithValue(
                    "@FatherName",
                    (object?)model.FatherName ?? DBNull.Value);

                cmd.Parameters.AddWithValue(
                    "@ProjectName",
                    model.ProjectName ?? "");

                cmd.Parameters.AddWithValue(
                    "@TrainingFrom",
                    string.IsNullOrEmpty(model.TrainingFrom)
                    ? DBNull.Value
                    : model.TrainingFrom);

                cmd.Parameters.AddWithValue(
                    "@TrainingTo",
                    string.IsNullOrEmpty(model.TrainingTo)
                    ? DBNull.Value
                    : model.TrainingTo);

                // ================= DATE OF ISSUE =================

                DateTime issueDate;

                if (model.ModeOFTraining == "Online" &&
                    DateTime.TryParse(model.TrainingTo,
                    out issueDate))
                {
                    cmd.Parameters.AddWithValue(
                        "@DateOfIssue",
                        issueDate);
                }
                else
                {
                    cmd.Parameters.AddWithValue(
                        "@DateOfIssue",
                        DBNull.Value);
                }

                cmd.Parameters.AddWithValue(
                    "@Course",
                    model.Course ?? "");

                cmd.Parameters.AddWithValue(
                    "@ModeOFTraining",
                    model.ModeOFTraining ?? "");

                cmd.Parameters.AddWithValue(
                    "@DateEntry",
                    DateTime.Now);

                cmd.ExecuteNonQuery();

                con.Close();

                return Ok(new
                {
                    success = true,
                    message = "Data Saved Successfully"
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

        // ================= CHECK CERTIFICATE EXISTS =================

        private bool CheckCertificateExists(string id)
        {
            string connStr =
                _config.GetConnectionString("defaultconnection");

            using SqlConnection con =
                new SqlConnection(connStr);

            con.Open();

            string sql =
                "SELECT 1 FROM CertificateNew WHERE CertificateId=@id";

            SqlCommand cmd =
                new SqlCommand(sql, con);

            cmd.Parameters.AddWithValue("@id", id);

            SqlDataReader dr = cmd.ExecuteReader();

            return dr.HasRows;
        }

        // ================= GENERATE RANDOM ID =================

        private string GenerateID()
        {
            Random r = new Random();

            string id = "";

            // First digit 1-9 hoga (0 nahi)
            id += r.Next(1, 10).ToString();

            // Remaining 5 digits
            for (int i = 0; i < 5; i++)
            {
                id += r.Next(0, 10).ToString();
            }

            return id;
        }
    }
}