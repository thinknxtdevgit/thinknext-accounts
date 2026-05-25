using System.ComponentModel.DataAnnotations;

namespace ThinknextSoft.Models
{
    public class Installment
    {
        public int IDNo { get; set; }
        [Key]
        public int InstalmentIdno { get; set; }       
        public DateTime? DueNextDate { get; set; }     
        public string? StudentName { get; set; }       
        public string? FatherName { get; set; }        
        public string? Comment { get; set; }           
        public decimal? AmountSubmited { get; set; }  
        public DateTime? DueAmounhtDate { get; set; }  
        public decimal? DueAmount { get; set; }        
        public string? MobileNo { get; set; }          
        public decimal? TotalFee { get; set; }

        public string? Course { get; set; }            
        public string? InstallmentName { get; set; }            
        public string? RemainingAmountInstallment { get; set; }            
        public int? PaidAmount { get; set; }            
    }
}
