namespace ThinknextSoft.Models
{
    public class LedgerAdmissionViewModel
    {
        public Ledger Ledger { get; set; } = new Ledger();
        public Enquiry Enquiry { get; set; } = new Enquiry();
        public Admission Admission { get; set; } = new Admission();
        public List<InstallmentViewModel> Installments { get; set; } = new List<InstallmentViewModel>();
        public List<Installment> PendingInstallments { get; set; } = new List<Installment>();
        public List<InstallmentDto> Installmentdata { get; set; }
        public List<Ledger> FeeHistory { get; set; } = new List<Ledger>();
        public List<LedgerSummaryDto> FeeHistorydate { get; set; } = new List<LedgerSummaryDto>();
        public List<LedgerSummaryDto> FeeHistoryA { get; set; }
        //public List<FeeHeadDto> FeeHeadDto { get; set; }
        public List<FeeHeadDto> FeeHeadDto { get; set; } = new List<FeeHeadDto>();
        public List<Ledger> PendingFee { get; set; } = new List<Ledger>();
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal TotalDebit { get; set; }
        public decimal TotalCredit { get; set; }
        public decimal TotalCash { get; set; }
        public decimal TotalBank { get; set; }
        public int TotalCancelled { get; set; }
        public decimal TotalCancelledAmount { get; set; }
        public string ChequeDraftBank { get; set; }
        public int TransactionCount { get; set; }
        public string CollegeName { get; set; }
        public string? LedgerName { get; set; }
        public string? ReceiptNo { get; set; }
        public string? idno { get; set; }
        public string? Session { get; set; }
        public decimal CreditAmount { get; set; }
        public decimal lastCredit { get; set; }
        public long? IDNo { get; set; }
        public string? Course { get; set; }
        public string? Batch { get; set; }
        public string? Semester { get; set; }
        public string? StudentName { get; set; }
        public string? FatherName { get; set; }
        public string? StudentMobileNo { get; set; }

        public List<Admission> Admissions { get; set; }
     
        public string TrainingMode { get; set; }
        public DateTime? AdmissionStart { get; set; }
        public DateTime? AdmissionEnd { get; set; }
        public DateTime? RegistrationStart { get; set; }
        public DateTime? RegistrationEnd { get; set; }
    }



    ////public class FeeHeadViewModel
    ////{
    ////    public string StudentName { get; set; }
    ////    public string FatherName { get; set; }
    ////    public string MotherName { get; set; }
    ////    public string CollegeName { get; set; }
    ////    public string Course { get; set; }
    ////    public string Batch { get; set; }
    ////    public string MobileNo { get; set; }
    ////    public string FatherMobileNo { get; set; }
    ////}
}
