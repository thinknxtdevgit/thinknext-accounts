using System.ComponentModel.DataAnnotations;

namespace ThinknextSoft.Models
{
    public class Mark
    {
        public int MarkId { get; set; }

        [Required(ErrorMessage = "Student is required")]
        [Display(Name = "Student Name")]
        public int StudentId { get; set; }   // FK Property

        public Student? Student { get; set; } // Navigation Property made nullable

        [Required(ErrorMessage = "Subject is required")]
        [Display(Name = "Subject Name")]
        public int SubjectId { get; set; }

        public Subject? Subject { get; set; } // Navigation Property made nullable

        [Required(ErrorMessage = "Marks are required")]
        public int MarksObtained { get; set; }
    }
}
