using System.ComponentModel.DataAnnotations;

namespace ThinknextSoft.Models
{
    public class MasterHeads
    {
         public string CollegeName { get; set; }
        [Key]
        public int ID { get; set; }
        public string Head { get; set; }
        
        
    }
}
