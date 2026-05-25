//using System.ComponentModel.DataAnnotations;

//namespace ThinknextSoft.Models
//{
//    public class Student
//    {
//        public int StudentId { get; set; }

//        [Required]
//        public string RollNo { get; set; }

//        [Required]
//        public string StudentName { get; set; }

//        [Required]
//        public int ClassId { get; set; }
//        public Classess Class { get; set; }
//    }
//}
using System.ComponentModel.DataAnnotations;

namespace ThinknextSoft.Models
{
    public class Subject
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        [Display(Name = "Class Name")]
        public int ClassId { get; set; }
        public Classess Class { get; set; }
        [Display(Name = "Teacher Name")]
        public int TeacherId { get; set; }
        public Teacher Teacher { get; set; }
    }
}
