using System.ComponentModel.DataAnnotations;

namespace ThinknextSoft.Models
{
    public class SubLedger
    {
        public string? Session { get; set; }

        [Required]
        [StringLength(255)]
        public string? CollegeName { get; set; }

        public string? TransactionType { get; set; }

        public long? TransactionID { get; set; }

        public string? LedgerName { get; set; }

        public int? ReceiptNo { get; set; }

        public string? Subhead { get; set; }

        public int? Debit { get; set; }

        public int? Credit { get; set; }

        public long? UserID { get; set; }
    }
}
