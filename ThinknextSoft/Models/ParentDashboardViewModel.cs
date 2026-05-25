namespace ThinknextSoft.Models
{
    public class ParentDashboardViewModel
    {
        public Student Student { get; set; }
        public List<Attendance> Attendance { get; set; }
        public List<Mark> Marks { get; set; }
        public List<Ledger> PaymentHistory { get; set; }
    }
}
