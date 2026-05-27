using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ThinknextSoft.Controllers
{
    [DynamicAuthorize]
    public class PaymentConfirmController : Controller
    {
        private readonly IConfiguration _configuration;

        public PaymentConfirmController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            return View();
        }

        // GET DATA
        [HttpGet]
        public JsonResult GetData(string startDate, string endDate)
        {
            List<object> list = new List<object>();
            string conn = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(conn))
            {
                // Status column ko select query mein rakha hai aur ordering normal rakhi hai kyunki UI khud divide karega
                string query = @"
                    SELECT 
                        EnquiryNo, StudentName, FatherName, MobileNumber, WhatsAppNumber, 
                        Email, CollegeName, Course, TrainingDuration, CoursesInterestedIn, 
                        StudentPhotoPath, Gender, companyname, TotalAmount, PaymentDate, 
                        PaymentScreenshot, Status
                    FROM Enquiries
                    WHERE CAST(PaymentDate AS DATE) BETWEEN @StartDate AND @EndDate
                    ORDER BY EnquiryNo DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);

                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        list.Add(new
                        {
                            Id = dr["EnquiryNo"],
                            StudentName = dr["StudentName"].ToString(),
                            FatherName = dr["FatherName"].ToString(),
                            MobileNumber = dr["MobileNumber"].ToString(),
                            WhatsAppNumber = dr["WhatsAppNumber"].ToString(),
                            Email = dr["Email"].ToString(),
                            CollegeName = dr["CollegeName"].ToString(),
                            Course = dr["Course"].ToString(),
                            TrainingDuration = dr["TrainingDuration"].ToString(),
                            CoursesInterestedIn = dr["CoursesInterestedIn"].ToString(),
                            StudentPhotoPath = dr["StudentPhotoPath"].ToString(),
                            Gender = dr["Gender"].ToString(),
                            companyname = dr["companyname"].ToString(),
                            TotalAmount = dr["TotalAmount"].ToString(),
                            PaymentDate = Convert.ToDateTime(dr["PaymentDate"]).ToString("dd-MM-yyyy"),
                            PaymentScreenshot = dr["PaymentScreenshot"].ToString(),
                            Status = dr["Status"].ToString() // <--- Yeh crucial hai frontend separation ke liye
                        });
                    }
                    con.Close();
                }
            }
            return Json(list);
        }

        // APPROVE
        [HttpPost]
        public JsonResult Approve(int id)
        {
            string conn = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(conn))
            {
                string query = @"
                    UPDATE Enquiries
                    SET Status = 'Approved'
                    WHERE EnquiryNo = @Id";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Id", id);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }

            return Json(new { success = true, message = "Status Updated Successfully" });
        }
    }
}