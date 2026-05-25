using System.ComponentModel.DataAnnotations;

namespace ThinknextSoft.Models
{
    public class Classess
    {
        public int ClassId { get; set; }

        [Required(ErrorMessage = "Class Name is required")]
        public string ClassName { get; set; }

        // Navigation Properties
        public ICollection<Student> Students { get; set; } = new List<Student>();
        public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
    }
}
