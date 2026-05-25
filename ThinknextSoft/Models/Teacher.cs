using System.ComponentModel.DataAnnotations;

namespace ThinknextSoft.Models
{
    public class Teacher
    {
        public int TeacherId { get; set; }

        [Required(ErrorMessage = "Teacher Name is required")]
        public string TeacherName { get; set; }

        public ICollection<Subject>? Subjects { get; set; }

    }
}
