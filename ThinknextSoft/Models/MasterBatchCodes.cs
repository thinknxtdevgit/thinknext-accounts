using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ThinknextSoft.Models
{
    public class MasterBatchCodes
    {
        [Key]
        public int id { get; set; }
        public string BatchCode { get; set; }
        [NotMapped]
        public string? BatchTiming { get; set; }
    }
}
