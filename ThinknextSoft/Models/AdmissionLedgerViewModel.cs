namespace ThinknextSoft.Models
{
    public class AdmissionLedgerViewModel
    {
        public long IDNo { get; set; }
        public string StudentName { get; set; }
        public DateTime? RigistationDate { get; set; }
        public DateTime? AdmissionDate { get; set; }
        public decimal? Debit { get; set; }
        public decimal? Credit { get; set; }
        public string InstallmentName { get; set; }
        public DateTime? InstallmentDate { get; set; }
    }

}
