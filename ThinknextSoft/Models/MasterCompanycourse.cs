using System.ComponentModel.DataAnnotations;

namespace ThinknextSoft.Models
{
    public class MasterCompanycourse
    {
        [Key]
        public int SerialNo { get; set; }
        public string Companies { get; set; }
        public string? Course { get; set; }
    }
}
