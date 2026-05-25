namespace ThinknextSoft.Models
{
    public class InstallmentDto
    {
        public string InstallmentName { get; set; }
        public decimal InstallmentPaid { get; set; }
        public string NextDateInstallment { get; set; }
        public decimal PaidAmount { get; set; }
        public long TransactionID { get; set; }


        public decimal RemainingAmount { get; set; }
        public bool IsCompleted { get; set; }
    }
}
