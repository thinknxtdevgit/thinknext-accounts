namespace ThinknextSoft.Models
{
    public class CancelledReceipt
    {
        public string CollegeName { get; set; }
        public DateTime? DateEntry { get; set; }
        public long? IDNo { get; set; }
        public string StudentName { get; set; }
        public string FatherName { get; set; }
        public int ReceiptNo { get; set; }
        public string LedgerName { get; set; }
        public string Particulars { get; set; }
        public string ModeOfPayment { get; set; }
        public decimal? Debit { get; set; }
        public decimal? Credit { get; set; }
        public decimal? Balance { get; set; }
        public DateTime? ChequeDraftDate { get; set; }
        public string ChequeDraftNo { get; set; }
        public string ChequeDraftBank { get; set; }
        public string Session { get; set; }
        public string UserID { get; set; }
        public string Comments { get; set; }
        public string Course { get; set; }
    }

}
