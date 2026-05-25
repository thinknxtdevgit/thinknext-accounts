namespace ThinknextSoft.Models
{
    public class LedgerSummaryDto
    {
        public decimal? CashAmount { get; set; }
        public decimal? OtherAmount { get; set; }
        public string? TransactionType { get; set; }

        public DateTime? DateEntry { get; set; }
        public double? IDNo { get; set; }
        public long TransactionID { get; set; }
        public string OnAccountOf { get; set; }
        public string ChequeDraftBank { get; set; }
        public string? StudentName { get; set; }
        public string? FatherName { get; set; }
        public int? ReceiptNo { get; set; }
        public decimal? Debit { get; set; }
        public decimal? Credit { get; set; }
        public string? ModeOfPayment { get; set; }
        public string? Course { get; set; }
        public string? Session { get; set; }
        public string? LedgerName { get; set; }
        public string? ChequeDraftNo { get; set; }
        public string? IsCanceled { get; set; }
        public string? ChequeDraftDate { get; set; }
        public string? Semester { get; set; }
        public decimal? Balance { get; set; }
        public string? StudentStatus { get; set; }
        public string? Particulars { get; set; }
    }

}
