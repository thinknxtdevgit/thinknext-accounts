using System.ComponentModel.DataAnnotations;

namespace ThinknextSoft.Models
{
    public class LeftStudentVM
    {
        public double? IDNo { get; set; }

        public int? ReceiptNo { get; set; }

        public string? StudentName { get; set; }

        public string? Course { get; set; }

        [Required]
        public string? LeftStatus { get; set; }

        [Required]
        public string? LeftReason { get; set; }
    }
}
