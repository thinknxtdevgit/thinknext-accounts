using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace ThinknextSoft.Models
{
    [Keyless]
    public class Pendingresult
    {
        public string? Session { get; set; }
        public string? CollegeName { get; set; }
        public long? IDNo { get; set; }
        public string? StudentName { get; set; }
        public string? FatherName { get; set; }
        public string? Course { get; set; }
        public string? StudentMobileNo { get; set; }
        public string? FatherMobileNo { get; set; }
        public string? StudentStatus { get; set; }
        public int? Debit { get; set; }
        public int? Credit { get; set; }

        // ✅ Computed balance
        [NotMapped]
        public int Balance => (Debit ?? 0) - (Credit ?? 0);
    }
}
