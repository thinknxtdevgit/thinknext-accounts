using System.ComponentModel.DataAnnotations;

namespace ThinknextSoft.Models
{
    public class MasterSession
    {
        [Key]
        public long id { get; set; }
        public string Session {  get; set; }  
    }
}
