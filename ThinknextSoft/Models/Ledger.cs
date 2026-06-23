using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ThinknextSoft.Models
{

    public class Ledger
    {
        public string? Session { get; set; }

        [Required]
        [StringLength(255)]
        public string? CollegeName { get; set; }
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long TransactionID { get; set; }
        public decimal? RefundAmount { get; set; }

        public DateTime? DateEntry { get; set; }

        public double? IDNo { get; set; }
        public bool? IsLateEntry { get; set; }
        // public int? IsCancel { get; set; }

        public string? UniRollNo { get; set; }
        public string? StudentName { get; set; }
        public string? FatherName { get; set; }
        public string? MotherName { get; set; }
        public string? Course { get; set; }
        public string? Class { get; set; }
        public string? Batch { get; set; }

        public string? ClassRollNo { get; set; }
        public string? Semester { get; set; }
        public string? SemesterID { get; set; }
        public string? Scheme { get; set; }
        public string? FeeCategory { get; set; }
        public string? ModeOfAdmission { get; set; }
        public string? Sex { get; set; }
        public string? OnAccountOf { get; set; }
        public string? Particulars { get; set; }
        public int? ReceiptNo { get; set; }
        public string? IsCanceled { get; set; }
        public int? Debit { get; set; }
        public int? Credit { get; set; }
        public int? Balance { get; set; }
        public string? LedgerName { get; set; }
        public string? TransactionType { get; set; }
        public string? ConcessionEntry { get; set; }
        public double? ConcessionAmount { get; set; }
        public string? ChequeDraftBank { get; set; }
        public string? ChequeDraftNo { get; set; }
        public string? ChequeDraftDate { get; set; }
        public string? ModeOfPayment { get; set; }
        public string? ReceiptType { get; set; }
        public long? RegistrationNo { get; set; }
        public string? UserID { get; set; }
        public DateTime? DisplayDate { get; set; }
        public string? Security { get; set; }
        public long? CashAmount { get; set; }
        public long? OtherAmount { get; set; }
        public string? Remarks { get; set; }

        public string? InstallmentName { get; set; }
        public int? InstallmentID { get; set; }
        public string? NextDateInstallment { get; set; }
        public string? InstallmentPaid { get; set; }
        public string? RemainingAmountInstallment { get; set; }
        [NotMapped]
        public string? Comments { get; set; }
        [NotMapped]
        public string? Category { get; set; }[NotMapped]
        public decimal? RemainingAmount { get; set; }
        [NotMapped]
        public string? ValueDate { get; set; }
        [NotMapped]
        public string? ChkTwo { get; set; }
        [NotMapped]
        public string? StudentMobileNo { get; set; }
        [NotMapped]
        public string? FatherMobileNo { get; set; }
        public DateTime? LeftDate { get; set; }

        [StringLength(100)]
        public string? LeftStatus { get; set; }

        [StringLength(500)]
        public string? LeftReason { get; set; }
    }
}
