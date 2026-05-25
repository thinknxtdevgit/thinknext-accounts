using System.ComponentModel.DataAnnotations;

namespace ThinknextSoft.Models
{
    public class SubjectViewModel
    {
        public int SubjectId { get; set; }

        [Required(ErrorMessage = "Subject Name is required")]
        public string SubjectName { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Class is required")]
        public int ClassId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Teacher is required")]
        public int TeacherId { get; set; }
    }
}
