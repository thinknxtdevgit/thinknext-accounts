using System.Data;

namespace ThinknextSoft.Models
{
    public class SemesterFeeViewModel
    {

        public int ID { get; set; }
        public string Head { get; set; }
        public long Credit { get; set; }             // VB.NET style: 0
        public long Debit { get; set; }              // Ledger-based
        public long BalanceHeadWise { get; set; }    // Ledger-based
        public long Concession { get; set; }
    }

}
