using System;
using System.ComponentModel.DataAnnotations;

namespace ThinknextSoft.Models
{
    public class Attendance
    {
        public int AttendanceId { get; set; }

        [Required(ErrorMessage = "Student is required")]
        public int StudentId { get; set; }

        public Student? Student { get; set; }  // Navigation property

        [Required(ErrorMessage = "Date is required")]
        public DateTime Date { get; set; }

        [Required(ErrorMessage = "Attendance status is required")]
        public bool IsPresent { get; set; }
    }
}
