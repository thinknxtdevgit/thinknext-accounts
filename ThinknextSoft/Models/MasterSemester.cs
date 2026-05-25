using System.ComponentModel.DataAnnotations;

namespace ThinknextSoft.Models
{
    public class MasterSemester
    {
        [Key]
        public int SemesterID { get; set; }
        public string Semester { get; set; }
    }
}
