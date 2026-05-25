namespace ThinknextSoft.Models
{
 public class InstallmentRowViewModel
{
    public string InstallmentName { get; set; }
    public string InstallmentPaid { get; set; }
    public string NextDateInstallment { get; set; }
    public decimal? PaidAmount { get; set; } // user input
}

}
