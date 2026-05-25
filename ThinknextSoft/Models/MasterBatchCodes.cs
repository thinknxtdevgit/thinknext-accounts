using System.ComponentModel.DataAnnotations;

namespace ThinknextSoft.Models
{
    public class MasterBatchCodes
    {
        [Key]
        public int id { get; set; }
        public string BatchCode { get; set; }
    }
}
