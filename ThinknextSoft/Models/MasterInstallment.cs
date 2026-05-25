using System.ComponentModel.DataAnnotations;

namespace ThinknextSoft.Models
{
    public class MasterInstallment
    {
        [Key]
        public int InstallmentID { get; set; }
        public string InstallmentName { get; set; }
    }

}
