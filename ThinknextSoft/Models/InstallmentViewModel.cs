namespace ThinknextSoft.Models
{
    public class InstallmentViewModel
    {
        public string InstallmentName { get; set; }
        public int? InstallmentID { get; set; }
        public string InstallmentPaid { get; set; }        
        public string? NextDateInstallment { get; set; }    
        public string PaidAmount { get; set; }
        public string RemainingAmountInstallment { get; set; }
        public bool IsCompleted { get; set; }
        public string Status { get; set; }
        public string StudentName { get; set; }
        public string FatherName { get; set; }
        public string CollegeName { get; set; }
        public string Course { get; set; }
        public double? IDNo { get; set; }
        public DateTime? DueDate { get; set; }
        public decimal? RemainingAmount { get; set; }
        public decimal Debit { get; set; }   // installment amount
        public decimal Credit { get; set; }  // paid amount
        public decimal Pending { get; set; } // remaining amount
        public long TransactionID { get; set; }
        public decimal? RefundAmount { get; set; }

    }

}
