namespace ThinknextSoft.Models
{
    public class PendingFeeViewModel
    {
        // Filter Fields
        public string CollegeName { get; set; }
        public string Courses { get; set; }
        public string Session { get; set; }
        public string Course { get; set; }
        public string StudentStatus { get; set; }
        public string TrainingType { get; set; }
        public bool UseDateFilter { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        // Result List
        public List<Pendingresult> Results { get; set; } = new List<Pendingresult>();
    }

}