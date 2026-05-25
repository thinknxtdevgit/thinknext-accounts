namespace ThinknextSoft.Models
{
    public class AttendanceViewModel
    {
        public DateTime Date { get; set; }

        public List<StudentAttendance> StudentAttendances { get; set; } = new List<StudentAttendance>();
    }


}
