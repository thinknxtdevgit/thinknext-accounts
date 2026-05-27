using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using ThinknextSoft.Dbcontext;

namespace ThinknextSoft.Controllers
{
    [DynamicAuthorize]
    public class CertificateController : Controller
    {
        private readonly AppDbcontext _context;
        private readonly IConfiguration _config;

        public CertificateController(
            AppDbcontext context,
            IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public IActionResult ViewCertificate()
        {
            return View();
        } 
        public IActionResult QrViewCertificate()
        {
            return View();
        }

            // ================= MANUAL ROUTE =================
            [HttpGet]
            [Route("api/Certificate/GetData/{value}")]
            [AllowAnonymous]
            public IActionResult GetCertificateData(string value)
            {
                try
                {
                    string connStr = _config.GetConnectionString("defaultconnection");

                    using SqlConnection con = new SqlConnection(connStr);
                    con.Open();

                    // ================= CERTIFICATE =================
                    string sql = @"
                SELECT  
                    StudentName,
                    FatherName,
                    Course,
                    Idno,
                    ModeOFTraining,
                    TrainingFrom,
                    TrainingTo,
                    DateOfIssue
                FROM CertificateNew
                WHERE CertificateId = @Value OR Idno = @Value";

                    SqlCommand cmd = new SqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@Value", value);

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (!dr.Read())
                    {
                        return BadRequest(new
                        {
                            success = false,
                            message = "Record not found"
                        });
                    }

                    string studentName = dr["StudentName"]?.ToString() ?? "";
                    string fatherName = dr["FatherName"]?.ToString() ?? "";
                    string course = dr["Course"]?.ToString() ?? "";
                    string idno = dr["Idno"]?.ToString() ?? "";
                    string mode = dr["ModeOFTraining"]?.ToString() ?? "Offline";
                    string from = dr["TrainingFrom"]?.ToString() ?? "";
                    string to = dr["TrainingTo"]?.ToString() ?? "";
                    string issue = dr["DateOfIssue"]?.ToString() ?? "";

                    dr.Close();

                    // ================= LEDGER =================
                    string ledgerSql = @"
                SELECT 
                    ISNULL(SUM(Debit),0) - ISNULL(SUM(Credit),0) AS Balance,
                    MAX(Sex) AS Sex
                FROM Ledger
                WHERE IDNo = @IDNo";

                    SqlCommand ledgerCmd = new SqlCommand(ledgerSql, con);
                    ledgerCmd.Parameters.AddWithValue("@IDNo", idno);

                    SqlDataReader dr2 = ledgerCmd.ExecuteReader();

                    decimal balance = 0;
                    string sex = "";

                    if (dr2.Read())
                    {
                        balance = Convert.ToDecimal(dr2["Balance"]);
                        sex = dr2["Sex"]?.ToString() ?? "";
                    }

                    dr2.Close();

                    // ================= CHECK BALANCE =================
                    if (balance > 0)
                    {
                        return BadRequest(new
                        {
                            success = false,
                            message = "Balance pending hai",
                            balance = balance
                        });
                    }

                    // ================= RESPONSE =================
                    return Ok(new
                    {
                        success = true,
                        studentName = studentName,
                        fatherName = fatherName,
                        course = course,
                        trainingFrom = from,
                        trainingTo = to,
                        dateOfIssue = issue,
                        idno = idno,
                        mode = mode,
                        sex = sex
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
