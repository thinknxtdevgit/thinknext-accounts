namespace ThinknextSoft.Models
{
    public class StudentAdmissionDto
    {
        public int Id { get; set; }
        public string StudentName { get; set; }
        public string FatherName { get; set; }
        public string MobileNumber { get; set; }
        public string EmailId { get; set; }
        public DateTime JoiningDate { get; set; }
        public string Duration { get; set; }
        public string Course { get; set; }
    }
}