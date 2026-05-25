namespace ThinknextSoft.Models
{
    public class CertificatePostModel
    {
        public string StudentName { get; set; }
        public string CourseName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Grade { get; set; }
        public IFormFile TrainingSignFile { get; set; } // File upload ke liye
        public IFormFile DirectorSignFile { get; set; }
    }
}
