namespace ThinknextSoft.Models
{
    public class LedgerReportViewModel
    {
        public string IDNo { get; set; }
        public string Name { get; set; }
        public string ReceiptNo { get; set; }
        public string PaymentMode { get; set; }
        public string BankName { get; set; }
        public string ChequeNo { get; set; }
        public DateTime? ChequeDate { get; set; }
        public double? Amount { get; set; }
        public string Remarks { get; set; }
        public DateTime? Date { get; set; }
    }

}
