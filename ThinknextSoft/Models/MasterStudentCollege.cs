using System.ComponentModel.DataAnnotations;

namespace ThinknextSoft.Models
{
    public class MasterStudentCollege
    {
        [Key]
        public int id { get; set; }
        public string StudentCollege{ get; set; }
    }
}

