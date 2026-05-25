using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace ThinknextSoft.Models
{
    public class Student
    {
        public int StudentId { get; set; }

        //[Required(ErrorMessage = "Roll No is required")]
        public string? RollNo { get; set; }

        [Required(ErrorMessage = "Student Name is required")]
        public string StudentName { get; set; }
        public string? ParentEmail { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a class")]
        [Display(Name = "Class Name")]
        public int ClassId { get; set; }
        public string? Email { get; set; }
        public Classess? Class { get; set; }  // Navigation property made nullable
    }
}
