using System.ComponentModel.DataAnnotations;

namespace ThinknextSoft.Models
{
    public class MasterCompany
    {
        [Key]
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
    }
}
