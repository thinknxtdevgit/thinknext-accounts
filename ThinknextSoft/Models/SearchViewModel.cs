using Org.BouncyCastle.Asn1.IsisMtt.X509;

namespace ThinknextSoft.Models
{
    // Models/SearchViewModel.cs
    public class SearchViewModel
    {
        public string IDNo { get; set; }
        public string StudentName { get; set; }
        public string FatherName { get; set; }
        public string PhoneNumber { get; set; }
        public string ReceiptNo { get; set; }

        public List<Ledger> Ledgers { get; set; }
        public List<Admission> Admissions { get; set; }

        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalRecords { get; set; }

        public int TotalPages => (int)Math.Ceiling((decimal)TotalRecords / PageSize);
    }


}
