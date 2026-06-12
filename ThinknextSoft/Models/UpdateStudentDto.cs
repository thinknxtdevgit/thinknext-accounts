namespace ThinknextSoft.Models
{
    public class UpdateStudentDto
    {
        public int Id { get; set; }
        public string StudentName { get; set; }
        public string EmailId { get; set; }
        public string Course { get; set; }
        public DateTime JoiningDate { get; set; }
    }
}
