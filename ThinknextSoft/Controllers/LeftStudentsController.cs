using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ThinknextSoft.Dbcontext;
using ThinknextSoft.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ThinknextSoft.Controllers
{
    public class LeftStudentsController : Controller
    {
        private readonly AppDbcontext _context;

        private readonly IConfiguration _configuration;

        public LeftStudentsController(
            AppDbcontext context,
            IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [Route("/api/LeftStudents/Search")]
        public async Task<IActionResult> Search(double idNo)
        {
            try
            {
                var list = new List<object>();

                decimal runningBalance = 0;
                decimal totalDebit = 0;
                decimal totalCredit = 0;

                using (SqlConnection con =
                    new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
                {
                    string query = @"
                SELECT 
                    TransactionID,
                    IDNo,
                    StudentName,
                    FatherName,
                    Course,
                    Batch,
                    Semester,
                    Debit,
                    Credit,
                    DateEntry
                FROM Ledger
                WHERE IDNo = @IDNo
                ORDER BY TransactionID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@IDNo", idNo);

                        await con.OpenAsync();

                        using (SqlDataReader dr = await cmd.ExecuteReaderAsync())
                        {
                            while (await dr.ReadAsync())
                            {
                                decimal debit = dr["Debit"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["Debit"]);
                                decimal credit = dr["Credit"] == DBNull.Value ? 0 : Convert.ToDecimal(dr["Credit"]);

                                // 🔥 RUNNING BALANCE CALCULATION
                                runningBalance = runningBalance + debit - credit;

                                totalDebit += debit;
                                totalCredit += credit;

                                list.Add(new
                                {
                                    TransactionID = dr["TransactionID"],
                                    IDNo = dr["IDNo"],
                                    StudentName = dr["StudentName"]?.ToString(),
                                    FatherName = dr["FatherName"]?.ToString(),
                                    Course = dr["Course"]?.ToString(),
                                    Batch = dr["Batch"]?.ToString(),
                                    Semester = dr["Semester"]?.ToString(),

                                    Debit = debit,
                                    Credit = credit,
                                    Balance = runningBalance,   

                                    DateEntry = dr["DateEntry"]
                                });
                            }
                        }
                    }
                }

              
                list.Add(new
                {
                    TransactionID = "TOTAL",
                    IDNo = "",
                    StudentName = "",
                    FatherName = "",
                    Course = "",
                    Batch = "",
                    Semester = "",

                    Debit = totalDebit,
                    Credit = totalCredit,
                    Balance = runningBalance,

                    DateEntry = ""
                });

                return Ok(new
                {
                    status = true,
                    data = list
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    status = false,
                    message = ex.Message
                });
            }
        }


        [HttpPost]
        [Route("/api/LeftStudents/Save")]
        public async Task<IActionResult> Save([FromBody] LeftStudentRequest model)
        {
            try
            {
                string connectionString = _configuration.GetConnectionString("DefaultConnection");

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    string query = @"
                UPDATE Ledger
                SET
                    LeftStatus = @LeftStatus,
                    LeftReason = @LeftReason,
                    LeftDate = GETDATE()
                WHERE IDNo = @IDNo";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@IDNo", model.IDNo);
                        cmd.Parameters.AddWithValue("@LeftStatus", model.LeftStatus ?? "");
                        cmd.Parameters.AddWithValue("@LeftReason", model.LeftReason ?? "");

                        await con.OpenAsync();

                        int rowsAffected = await cmd.ExecuteNonQueryAsync();

                        return Ok(new
                        {
                            status = true,
                            message = $"{rowsAffected} rows updated successfully"
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    status = false,
                    message = ex.Message
                });
            }
        }

        public class LeftStudentRequest
        {
            public double IDNo { get; set; }
            public string? LeftStatus { get; set; }
            public string? LeftReason { get; set; }
        }
    }
}