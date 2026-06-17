using System;

namespace ThinknextSoft.Models
{
    public class PendingFeeDTO
    {
        public double? IDNo { get; set; }
        public string? StudentName { get; set; }
        public string? FatherName { get; set; }
        public string? Course { get; set; }
        public int TotalDebit { get; set; }      // <- changed to int
        public int TotalCredit { get; set; }     // <- changed to int
        public int PendingFee { get; set; }      // <- changed to int
        public DateTime? LastTransactionDate { get; set; }
        public string? StudentMobileNo { get; set; }
        public string? EmailID { get; set; }
    }
}
